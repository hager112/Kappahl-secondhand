namespace Kappahl.Api.Dtos;

// En rad i ändringshistoriken för ett plagg (US-2.10)
public record ChangeLogResponse(
    string Field,
    string? OldValue,
    string? NewValue,
    string ChangedBy,
    DateTime ChangedAt); 