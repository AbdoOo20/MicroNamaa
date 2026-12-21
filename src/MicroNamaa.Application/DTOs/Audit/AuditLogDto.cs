namespace MicroNamaa.Application.DTOs.Audit;

/// <summary>
/// One change. Summary is a ready Arabic sentence ("محمد صالحين أضاف العميل «أحمد علي»"); RecordName is the name or code of the
/// record (even if it was deleted later); Changes lists the fields. OldValues and NewValues keep the raw JSON.
/// </summary>
public record AuditLogDto(
    long Id,
    int? UserId,
    string? UserName,
    int? MerchantId,
    string Action,
    string ActionLabel,
    string EntityName,
    string EntityLabel,
    string? EntityId,
    string? RecordName,
    string Summary,
    IReadOnlyList<AuditChangeDto> Changes,
    string? OldValues,
    string? NewValues,
    string? IpAddress,
    DateTime CreatedAt);
