using System.Data;
using AuditLog.Application.AuditEvents.Verification;
using AuditLog.Infrastructure.Hashing;
using Microsoft.EntityFrameworkCore;

namespace AuditLog.Infrastructure.Persistence.Verification;

public sealed class AuditChainVerifier : IAuditChainVerifier
{
    private readonly AuditLogDbContext _dbContext;
    private readonly AuditChainVerificationEvaluator _evaluator;

    public AuditChainVerifier(
        AuditLogDbContext dbContext,
        AuditEventHashCalculator hashCalculator)
    {
        ArgumentNullException.ThrowIfNull(dbContext);
        ArgumentNullException.ThrowIfNull(hashCalculator);
        _dbContext = dbContext;
        _evaluator = new AuditChainVerificationEvaluator(hashCalculator);
    }

    public async Task<AuditChainVerificationResult> VerifyAsync(
        CancellationToken cancellationToken)
    {
        await using var transaction = await _dbContext.Database.BeginTransactionAsync(
            IsolationLevel.RepeatableRead,
            cancellationToken);

        await _dbContext.Database.ExecuteSqlRawAsync(
            "SET TRANSACTION READ ONLY",
            cancellationToken);

        var events = await _dbContext.AuditEvents
            .AsNoTracking()
            .OrderBy(record => record.ChainPosition)
            .ToListAsync(cancellationToken);

        var heads = await _dbContext.AuditChainHeads
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var result = _evaluator.Verify(events, heads);
        await transaction.CommitAsync(cancellationToken);

        return result;
    }
}
