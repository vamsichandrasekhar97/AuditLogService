namespace AuditLog.Application.AuditEvents.Verification;

public sealed class VerifyAuditChainUseCase
{
    private readonly IAuditChainVerifier _verifier;

    public VerifyAuditChainUseCase(IAuditChainVerifier verifier)
    {
        ArgumentNullException.ThrowIfNull(verifier);
        _verifier = verifier;
    }

    public Task<AuditChainVerificationResult> ExecuteAsync(
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return _verifier.VerifyAsync(cancellationToken);
    }
}
