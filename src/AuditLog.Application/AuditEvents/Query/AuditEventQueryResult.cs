namespace AuditLog.Application.AuditEvents.Query;

public sealed record AuditEventQueryResult(
    IReadOnlyList<AuditEventQueryItem> Items,
    long UpperBoundChainPosition,
    long? NextAfterChainPosition);
