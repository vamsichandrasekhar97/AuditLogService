using AuditLog.Application.AuditEvents.Query;
using AuditLog.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace AuditLog.Infrastructure.Persistence;

public sealed class AuditEventQueryReader : IAuditEventQueryReader
{
    private readonly AuditLogDbContext _dbContext;

    public AuditEventQueryReader(AuditLogDbContext dbContext)
    {
        ArgumentNullException.ThrowIfNull(dbContext);
        _dbContext = dbContext;
    }

    public async Task<AuditEventQueryResult> QueryAsync(
        AuditEventQuery query,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);
        ArgumentNullException.ThrowIfNull(query.Filters);

        var upperBound = query.UpperBoundChainPosition ??
            await GetCurrentHeadPositionAsync(cancellationToken);

        var events = _dbContext.AuditEvents
            .AsNoTracking()
            .Where(record => record.ChainPosition <= upperBound);

        if (query.AfterChainPosition.HasValue)
        {
            events = events.Where(
                record => record.ChainPosition > query.AfterChainPosition.Value);
        }

        var filters = query.Filters;
        if (filters.EventId.HasValue)
        {
            events = events.Where(record => record.EventId == filters.EventId.Value);
        }

        if (filters.EventType is not null)
        {
            events = events.Where(record => record.EventType == filters.EventType);
        }

        if (filters.ActorId is not null)
        {
            events = events.Where(record => record.ActorId == filters.ActorId);
        }

        if (filters.ResourceType is not null)
        {
            events = events.Where(
                record => record.ResourceType == filters.ResourceType &&
                          record.ResourceId == filters.ResourceId);
        }

        if (filters.TimestampFrom.HasValue)
        {
            events = events.Where(
                record => record.Timestamp >= filters.TimestampFrom.Value);
        }

        if (filters.TimestampTo.HasValue)
        {
            events = events.Where(
                record => record.Timestamp < filters.TimestampTo.Value);
        }

        var selectedEvents = await events
            .OrderBy(record => record.ChainPosition)
            .Take(query.PageSize + 1)
            .ToListAsync(cancellationToken);

        var hasMore = selectedEvents.Count > query.PageSize;
        var pageEvents = selectedEvents.Take(query.PageSize).ToArray();
        var items = pageEvents
            .Select(ToQueryItem)
            .ToArray();
        long? nextPosition = hasMore ? pageEvents[^1].ChainPosition : null;

        return new AuditEventQueryResult(items, upperBound, nextPosition);
    }

    private async Task<long> GetCurrentHeadPositionAsync(CancellationToken cancellationToken)
    {
        var head = await _dbContext.AuditChainHeads
            .AsNoTracking()
            .SingleOrDefaultAsync(
                record => record.ChainKey == AuditChainHeadStateValidator.GlobalChainKey,
                cancellationToken);

        if (head is null || head.LastChainPosition < 0)
        {
            throw new InvalidOperationException(
                "The global chain head is missing or invalid.");
        }

        return head.LastChainPosition;
    }

    private static AuditEventQueryItem ToQueryItem(AuditEventRecord record) =>
        new(
            record.EventId,
            record.EventType,
            record.ActorId,
            record.ResourceType,
            record.ResourceId,
            record.Payload?.Clone(),
            record.Timestamp,
            record.ChainPosition,
            record.PreviousHash.ToArray(),
            record.EventHash.ToArray(),
            record.CanonicalizationVersion);
}
