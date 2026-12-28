using AuditLog.Domain.AuditEvents;

namespace AuditLog.Application.AuditEvents.Append;

public interface IAuditEventAppender
{
    /// <summary>
    /// Appends an audit event. Successful completion means the append has been committed.
    /// </summary>
    Task<AuditEventAppendMetadata> AppendAsync(
        AuditEvent auditEvent,
        CancellationToken cancellationToken);
}
