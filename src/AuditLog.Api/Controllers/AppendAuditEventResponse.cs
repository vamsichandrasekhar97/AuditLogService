namespace AuditLog.Api.Controllers;

/// <summary>Identifiers and chain position assigned to an appended audit event.</summary>
public sealed record AppendAuditEventResponse(
    Guid EventId,
    DateTimeOffset Timestamp,
    long ChainPosition);
