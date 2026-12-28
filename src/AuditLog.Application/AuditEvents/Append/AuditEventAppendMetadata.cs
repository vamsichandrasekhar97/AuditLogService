namespace AuditLog.Application.AuditEvents.Append;

public sealed record AuditEventAppendMetadata(
    long ChainPosition,
    byte[] PreviousHash,
    byte[] EventHash,
    short CanonicalizationVersion);
