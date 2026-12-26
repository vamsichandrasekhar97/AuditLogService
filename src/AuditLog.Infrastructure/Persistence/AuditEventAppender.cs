using AuditLog.Application.AuditEvents.Append;
using AuditLog.Domain.AuditEvents;
using AuditLog.Infrastructure.Persistence.Entities;

namespace AuditLog.Infrastructure.Persistence;

public sealed class AuditEventAppender : IAuditEventAppender
{
    private readonly AuditLogDbContext _dbContext;

    public AuditEventAppender(AuditLogDbContext dbContext)
    {
        ArgumentNullException.ThrowIfNull(dbContext);
        _dbContext = dbContext;
    }

    public async Task AppendAsync(AuditEvent auditEvent, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(auditEvent);

        _dbContext.AuditEvents.Add(new AuditEventRecord
        {
            EventId = auditEvent.EventId,
            EventType = auditEvent.EventType,
            ActorId = auditEvent.ActorId,
            ResourceType = auditEvent.ResourceType,
            ResourceId = auditEvent.ResourceId,
            Payload = auditEvent.Payload,
            Timestamp = auditEvent.Timestamp
        });

        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
