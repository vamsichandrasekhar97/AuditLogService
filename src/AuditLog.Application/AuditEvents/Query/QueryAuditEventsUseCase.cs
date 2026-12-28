namespace AuditLog.Application.AuditEvents.Query;

public sealed class QueryAuditEventsUseCase
{
    private readonly IAuditEventQueryReader _queryReader;

    public QueryAuditEventsUseCase(IAuditEventQueryReader queryReader)
    {
        ArgumentNullException.ThrowIfNull(queryReader);
        _queryReader = queryReader;
    }

    public Task<AuditEventQueryResult> ExecuteAsync(
        AuditEventQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        ArgumentNullException.ThrowIfNull(query.Filters);
        cancellationToken.ThrowIfCancellationRequested();

        if (query.PageSize is < 1 or > AuditEventQuery.MaximumPageSize)
        {
            throw new ArgumentOutOfRangeException(
                nameof(query),
                $"Page size must be between 1 and {AuditEventQuery.MaximumPageSize}.");
        }

        if ((query.AfterChainPosition is null) != (query.UpperBoundChainPosition is null) ||
            (query.AfterChainPosition.HasValue &&
             (query.AfterChainPosition.Value < 1 ||
              query.UpperBoundChainPosition!.Value <= query.AfterChainPosition.Value)))
        {
            throw new ArgumentException("The query cursor is invalid.", nameof(query));
        }

        return _queryReader.QueryAsync(query, cancellationToken);
    }
}
