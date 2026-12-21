using System.ComponentModel.DataAnnotations;

using MicroNamaa.Application.Common;

namespace MicroNamaa.Application.DTOs.Audit;

public class AuditLogQuery : PagedQuery
{
    /// <summary>Customer, Product, SalesInvoice... (see EntityName in the results).</summary>
    [MaxLength(100)]
    public string? EntityName { get; set; }

    [MaxLength(100)]
    public string? EntityId { get; set; }

    /// <summary>Create, Update or Delete.</summary>
    [MaxLength(20)]
    public string? Action { get; set; }

    public int? UserId { get; set; }

    /// <summary>Platform admins only; a merchant always sees its own log.</summary>
    public int? MerchantId { get; set; }

    /// <summary>Libyan date, included.</summary>
    public DateOnly? From { get; set; }

    /// <summary>Libyan date, included.</summary>
    public DateOnly? To { get; set; }
}
