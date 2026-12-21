using System.Globalization;

using System.Text.Json;

using Microsoft.EntityFrameworkCore;

using MicroNamaa.Application.Abstractions;

using MicroNamaa.Application.Common;

using MicroNamaa.Application.DTOs.Audit;

using MicroNamaa.Domain.Entities;

namespace MicroNamaa.Application.Services.Audit;

public class AuditLogService(IUnitOfWork unitOfWork, IUserAppService userAppService) : IAuditLogService
{
    /// <summary>Fields that hold the id of another record, and the kind of record they point to.</summary>
    private static readonly Dictionary<string, string> ReferenceFields = new(StringComparer.Ordinal)
    {
        ["CategoryId"] = "Category",

        ["ProductId"] = "Product",

        ["CustomerId"] = "Customer",

        ["SupplierId"] = "Supplier",

        ["WarehouseId"] = "Warehouse",

        ["DefaultWarehouseId"] = "Warehouse",

        ["BranchId"] = "Branch",

        ["RegisterId"] = "Register",

        ["CashierId"] = "User",

        ["UserId"] = "User",

        ["OpenedById"] = "User",

        ["AnsweredById"] = "User"
    };

    /// <summary>The id and name of a record, built with an object initializer so EF can translate it.</summary>
    private sealed class NameRow
    {
        public long Id { get; init; }

        public string Name { get; init; } = string.Empty;
    }

    private sealed record RawLog(long Id, int? UserId, string? UserName, int? MerchantId, string Action, string EntityName, string? EntityId, string? OldValues, string? NewValues, string? IpAddress, DateTime CreatedAt);

    public async Task<Result<PagedResult<AuditLogDto>>> GetAllAsync(AuditLogQuery query, CancellationToken cancellationToken = default)
    {
        var logs = unitOfWork.Repository<AuditLog>().Query();

        var merchantId = userAppService.IsAdmin ? query.MerchantId : userAppService.RequiredMerchantId;

        if (merchantId is { } merchant)
        {
            logs = logs.Where(log => log.MerchantId == merchant);
        }

        if (!string.IsNullOrWhiteSpace(query.EntityName))
        {
            logs = logs.Where(log => log.EntityName == query.EntityName);
        }

        if (!string.IsNullOrWhiteSpace(query.EntityId))
        {
            logs = logs.Where(log => log.EntityId == query.EntityId);
        }

        if (!string.IsNullOrWhiteSpace(query.Action))
        {
            logs = logs.Where(log => log.Action == query.Action);
        }

        if (query.UserId is { } userId)
        {
            logs = logs.Where(log => log.UserId == userId);
        }

        if (query.From is not null || query.To is not null)
        {
            var range = DateRange.FromLocalDates(query.From, query.To);

            logs = logs.Where(log => log.CreatedAt >= range.From && log.CreatedAt < range.To);
        }

        var users = unitOfWork.Repository<User>().Query().IgnoreQueryFilters();

        var page = await logs
            .OrderByDescending(log => log.Id)
            .ToPagedResultAsync(
                pageQuery => pageQuery.Select(log => new RawLog(log.Id, log.UserId, users.Where(user => user.Id == log.UserId).Select(user => user.FullName).FirstOrDefault(), log.MerchantId, log.Action, log.EntityName, log.EntityId, log.OldValues, log.NewValues, log.IpAddress, log.CreatedAt)),
                query.Page,
                query.PageSize,
                cancellationToken);

        var parsed = page.Items.Select(log => (Log: log, Old: Parse(log.OldValues), New: Parse(log.NewValues))).ToList();

        // Every record mentioned on this page (the changed record and the ids inside its fields), read in one query per kind.
        var wanted = new Dictionary<string, HashSet<long>>();

        foreach (var (log, oldValues, newValues) in parsed)
        {
            if (long.TryParse(log.EntityId, out var entityId))
            {
                Want(wanted, log.EntityName, entityId);
            }

            foreach (var (field, value) in oldValues.Concat(newValues))
            {
                if (ReferenceFields.TryGetValue(field, out var kind) && value.ValueKind == JsonValueKind.Number && value.TryGetInt64(out var id))
                {
                    Want(wanted, kind, id);
                }
            }

            if (log.EntityName is "CustomerBalanceEntry" or "SupplierBalanceEntry" or "StaffPermission")
            {
                foreach (var (field, value) in newValues.Concat(oldValues))
                {
                    if (field is "CustomerId" or "SupplierId" or "UserId" && value.TryGetInt64(out var owner))
                    {
                        Want(wanted, ReferenceFields[field], owner);
                    }
                }
            }
        }

        var names = await ResolveNamesAsync(wanted, cancellationToken);

        var items = parsed.Select(row => ToDto(row.Log, row.Old, row.New, names)).ToList();

        return Result<PagedResult<AuditLogDto>>.Ok(new PagedResult<AuditLogDto>(items, page.Page, page.PageSize, page.TotalCount));
    }

    private static AuditLogDto ToDto(RawLog log, Dictionary<string, JsonElement> oldValues, Dictionary<string, JsonElement> newValues, Dictionary<(string Kind, long Id), string> names)
    {
        string? recordName = long.TryParse(log.EntityId, out var entityId) ? names.GetValueOrDefault((log.EntityName, entityId)) : null;

        // A statement line or a permission is named after its customer, supplier or user.
        if (log.EntityName is "CustomerBalanceEntry" or "SupplierBalanceEntry" or "StaffPermission")
        {
            var values = newValues.Count > 0 ? newValues : oldValues;

            var (field, kind) = log.EntityName switch
            {
                "CustomerBalanceEntry" => ("CustomerId", "Customer"),

                "SupplierBalanceEntry" => ("SupplierId", "Supplier"),

                _ => ("UserId", "User")
            };

            if (values.TryGetValue(field, out var owner) && owner.TryGetInt64(out var ownerId) && names.TryGetValue((kind, ownerId), out var ownerName))
            {
                recordName = ownerName;
            }
        }

        var changes = newValues.Keys.Union(oldValues.Keys)
            .Where(field => !AuditLabels.Hidden.Contains(field))
            .Select(field => new AuditChangeDto(
                field,
                AuditLabels.Field(field),
                oldValues.TryGetValue(field, out var before) ? Readable(log.EntityName, field, before, names) : null,
                newValues.TryGetValue(field, out var after) ? Readable(log.EntityName, field, after, names) : null))
            .Where(change => change.OldValue is not null || change.NewValue is not null)
            .ToList();

        var who = log.UserName ?? "النظام";

        var what = AuditLabels.Entity(log.EntityName);

        var summary = recordName is null ? $"{who} {AuditLabels.Verb(log.Action)} {what}" : $"{who} {AuditLabels.Verb(log.Action)} {what} «{recordName}»";

        return new AuditLogDto(log.Id, log.UserId, log.UserName, log.MerchantId, log.Action, AuditLabels.Action(log.Action), log.EntityName, what, log.EntityId, recordName, summary, changes, log.OldValues, log.NewValues, log.IpAddress, DateTime.SpecifyKind(log.CreatedAt, DateTimeKind.Utc));
    }

    private static string? Readable(string entityName, string field, JsonElement value, Dictionary<(string Kind, long Id), string> names)
    {
        switch (value.ValueKind)
        {
            case JsonValueKind.Null or JsonValueKind.Undefined:
                return null;

            case JsonValueKind.True:
                return "نعم";

            case JsonValueKind.False:
                return "لا";

            case JsonValueKind.Number when value.TryGetInt64(out var number):
                if (ReferenceFields.TryGetValue(field, out var kind))
                {
                    return names.GetValueOrDefault((kind, number), $"#{number}");
                }

                var text = number.ToString(CultureInfo.InvariantCulture);

                return AuditLabels.EnumValue(entityName, field, text) ?? text;

            case JsonValueKind.Number:
                return value.GetDecimal().ToString("0.###", CultureInfo.InvariantCulture);

            case JsonValueKind.String when (field.EndsWith("At", StringComparison.Ordinal) || field.EndsWith("Date", StringComparison.Ordinal)) && value.TryGetDateTime(out var moment):
                return LibyaTime.ToLocal(DateTime.SpecifyKind(moment, DateTimeKind.Utc)).ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);

            case JsonValueKind.String:
                var raw = value.GetString();

                return raw is null ? null : AuditLabels.EnumValue(entityName, field, raw) ?? raw;

            default:
                return value.GetRawText();
        }
    }

    private async Task<Dictionary<(string Kind, long Id), string>> ResolveNamesAsync(Dictionary<string, HashSet<long>> wanted, CancellationToken cancellationToken)
    {
        var names = new Dictionary<(string, long), string>();

        async Task Load<T>(string kind, Func<IQueryable<T>, List<long>, IQueryable<NameRow>> select) where T : class
        {
            if (!wanted.TryGetValue(kind, out var ids) || ids.Count == 0)
            {
                return;
            }

            // Deleted records keep their name in the log.
            var rows = await select(unitOfWork.Repository<T>().Query().IgnoreQueryFilters(), [.. ids]).ToListAsync(cancellationToken);

            foreach (var row in rows)
            {
                names[(kind, row.Id)] = row.Name;
            }
        }

        await Load<Customer>("Customer", (rows, ids) => rows.Where(row => ids.Contains(row.Id)).Select(row => new NameRow { Id = row.Id, Name = row.Name }));

        await Load<Supplier>("Supplier", (rows, ids) => rows.Where(row => ids.Contains(row.Id)).Select(row => new NameRow { Id = row.Id, Name = row.Name }));

        await Load<Product>("Product", (rows, ids) => rows.Where(row => ids.Contains(row.Id)).Select(row => new NameRow { Id = row.Id, Name = row.Name }));

        await Load<Category>("Category", (rows, ids) => rows.Where(row => ids.Contains(row.Id)).Select(row => new NameRow { Id = row.Id, Name = row.Name }));

        await Load<Warehouse>("Warehouse", (rows, ids) => rows.Where(row => ids.Contains(row.Id)).Select(row => new NameRow { Id = row.Id, Name = row.Name }));

        await Load<Branch>("Branch", (rows, ids) => rows.Where(row => ids.Contains(row.Id)).Select(row => new NameRow { Id = row.Id, Name = row.Name }));

        await Load<Register>("Register", (rows, ids) => rows.Where(row => ids.Contains(row.Id)).Select(row => new NameRow { Id = row.Id, Name = row.Name }));

        await Load<Promotion>("Promotion", (rows, ids) => rows.Where(row => ids.Contains(row.Id)).Select(row => new NameRow { Id = row.Id, Name = row.Name }));

        await Load<Merchant>("Merchant", (rows, ids) => rows.Where(row => ids.Contains(row.Id)).Select(row => new NameRow { Id = row.Id, Name = row.Name }));

        await Load<MerchantApplication>("MerchantApplication", (rows, ids) => rows.Where(row => ids.Contains(row.Id)).Select(row => new NameRow { Id = row.Id, Name = row.BusinessName }));

        await Load<User>("User", (rows, ids) => rows.Where(row => ids.Contains(row.Id)).Select(row => new NameRow { Id = row.Id, Name = row.FullName }));

        await Load<Ticket>("Ticket", (rows, ids) => rows.Where(row => ids.Contains(row.Id)).Select(row => new NameRow { Id = row.Id, Name = row.Subject }));

        await Load<SalesInvoice>("SalesInvoice", (rows, ids) => rows.Where(row => ids.Contains(row.Id)).Select(row => new NameRow { Id = row.Id, Name = "INV-" + row.Number }));

        await Load<SalesReturn>("SalesReturn", (rows, ids) => rows.Where(row => ids.Contains(row.Id)).Select(row => new NameRow { Id = row.Id, Name = "RET-" + row.Number }));

        await Load<PurchaseOrder>("PurchaseOrder", (rows, ids) => rows.Where(row => ids.Contains(row.Id)).Select(row => new NameRow { Id = row.Id, Name = "PO-" + row.Number }));

        // Document codes are padded the same way as everywhere else (INV-000012).
        foreach (var key in names.Keys.Where(key => key.Item1 is "SalesInvoice" or "SalesReturn" or "PurchaseOrder").ToList())
        {
            var number = long.Parse(names[key][(names[key].IndexOf('-') + 1)..], CultureInfo.InvariantCulture);

            names[key] = key.Item1 switch
            {
                "SalesInvoice" => SalesInvoice.FormatCode(number),

                "SalesReturn" => SalesReturn.FormatCode(number),

                _ => PurchaseOrder.FormatCode(number)
            };
        }

        return names;
    }

    private static void Want(Dictionary<string, HashSet<long>> wanted, string kind, long id)
    {
        if (!wanted.TryGetValue(kind, out var ids))
        {
            wanted[kind] = ids = [];
        }

        ids.Add(id);
    }

    private static Dictionary<string, JsonElement> Parse(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return [];
        }

        try
        {
            return JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(json) ?? [];
        }

        catch (JsonException)
        {
            return [];
        }
    }
}
