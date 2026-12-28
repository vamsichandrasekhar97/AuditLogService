namespace AuditLog.Application.AuditEvents.Verification;

public sealed record AuditChainInconsistency(
    long? ChainPosition,
    Guid? EventId,
    AuditChainVerificationViolation Violation);
