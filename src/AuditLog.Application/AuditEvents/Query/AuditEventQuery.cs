namespace AuditLog.Application.AuditEvents.Query;

public sealed record AuditEventQuery(
    AuditEventQueryFilters Filters,
    int PageSize,
    long? AfterChainPosition,
    long? UpperBoundChainPosition)
{
    public const int DefaultPageSize = 50;

    public const int MaximumPageSize = 200;
}
