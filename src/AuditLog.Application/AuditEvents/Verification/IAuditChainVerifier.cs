namespace AuditLog.Application.AuditEvents.Verification;

public interface IAuditChainVerifier
{
    Task<AuditChainVerificationResult> VerifyAsync(CancellationToken cancellationToken);
}
