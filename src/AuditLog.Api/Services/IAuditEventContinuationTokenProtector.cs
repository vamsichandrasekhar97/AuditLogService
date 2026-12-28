using AuditLog.Application.AuditEvents.Query;

namespace AuditLog.Api.Services;

public interface IAuditEventContinuationTokenProtector
{
    string Protect(AuditEventQuery query);

    bool TryUnprotect(string token, out AuditEventQuery? query);
}
