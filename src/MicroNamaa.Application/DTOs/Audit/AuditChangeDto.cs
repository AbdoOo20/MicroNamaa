namespace MicroNamaa.Application.DTOs.Audit;

/// <summary>One changed field, ready to show: the Arabic field name and readable old and new values (names instead of ids, labels instead of enum numbers).</summary>
public record AuditChangeDto(string Field, string FieldLabel, string? OldValue, string? NewValue);
