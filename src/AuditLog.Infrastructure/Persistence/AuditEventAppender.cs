using AuditLog.Application.AuditEvents.Append;
using AuditLog.Domain.AuditEvents;
using AuditLog.Infrastructure.Hashing;
using AuditLog.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace AuditLog.Infrastructure.Persistence;

public sealed class AuditEventAppender : IAuditEventAppender
{
    private readonly AuditLogDbContext _dbContext;
    private readonly AuditEventHashCalculator _hashCalculator;

    public AuditEventAppender(
        AuditLogDbContext dbContext,
        AuditEventHashCalculator hashCalculator)
    {
        ArgumentNullException.ThrowIfNull(dbContext);
        ArgumentNullException.ThrowIfNull(hashCalculator);
        _dbContext = dbContext;
        _hashCalculator = hashCalculator;
    }

    public async Task<AuditEventAppendMetadata> AppendAsync(
        AuditEvent auditEvent,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(auditEvent);

        await using var transaction =
            await _dbContext.Database.BeginTransactionAsync(cancellationToken);

        var lockedHeads = await _dbContext.AuditChainHeads
            .FromSqlInterpolated($"""
                SELECT chain_key, last_chain_position, last_hash
                FROM public.audit_chain_head
                WHERE chain_key = {AuditChainHeadStateValidator.GlobalChainKey}
                FOR UPDATE
                """)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        if (lockedHeads.Count != 1)
        {
            throw new InvalidOperationException(
                "The global chain-head row is missing or is not unique.");
        }

        var head = lockedHeads[0];
        var nextPosition = AuditChainHeadStateValidator.GetNextChainPosition(head);
        var previousHash = head.LastHash.ToArray();
        var eventHash = _hashCalculator.ComputeHash(auditEvent, previousHash);

        _dbContext.AuditEvents.Add(new AuditEventRecord
        {
            EventId = auditEvent.EventId,
            EventType = auditEvent.EventType,
            ActorId = auditEvent.ActorId,
            ResourceType = auditEvent.ResourceType,
            ResourceId = auditEvent.ResourceId,
            Payload = auditEvent.Payload,
            Timestamp = auditEvent.Timestamp,
            ChainPosition = nextPosition,
            PreviousHash = previousHash,
            EventHash = eventHash,
            CanonicalizationVersion = AuditEventHashCalculator.CanonicalizationVersion
        });

        await _dbContext.SaveChangesAsync(false, cancellationToken);

        var updatedHeads = await _dbContext.AuditChainHeads
            .Where(record =>
                record.ChainKey == AuditChainHeadStateValidator.GlobalChainKey &&
                record.LastChainPosition == head.LastChainPosition)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(record => record.LastChainPosition, nextPosition)
                    .SetProperty(record => record.LastHash, eventHash),
                cancellationToken);

        if (updatedHeads != 1)
        {
            throw new InvalidOperationException(
                "The global chain head changed unexpectedly during the append.");
        }

        await transaction.CommitAsync(cancellationToken);
        _dbContext.ChangeTracker.AcceptAllChanges();

        return new AuditEventAppendMetadata(
            nextPosition,
            previousHash,
            eventHash,
            AuditEventHashCalculator.CanonicalizationVersion);
    }
}
