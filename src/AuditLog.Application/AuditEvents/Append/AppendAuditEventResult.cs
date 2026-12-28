namespace AuditLog.Application.AuditEvents.Append;

public sealed record AppendAuditEventResult(
    Guid EventId,
    DateTimeOffset Timestamp,
    long ChainPosition,
    byte[] PreviousHash,
    byte[] EventHash,
    short CanonicalizationVersion);
