namespace AuditLog.Application.AuditEvents.Verification;

public sealed record AuditChainVerificationResult(
    bool IsValid,
    long CheckedEventCount,
    AuditChainInconsistency? FirstInconsistency);
