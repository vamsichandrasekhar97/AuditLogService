namespace AuditLog.Api.Controllers;

/// <summary>Identifies the appended client-account access audit event.</summary>
public sealed record RecordClientAccountAccessResponse(
    Guid EventId,
    DateTimeOffset Timestamp,
    long ChainPosition);
