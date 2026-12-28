namespace AuditLog.Application.AuditEvents.Query;

public interface IAuditEventQueryReader
{
    Task<AuditEventQueryResult> QueryAsync(
        AuditEventQuery query,
        CancellationToken cancellationToken);
}
