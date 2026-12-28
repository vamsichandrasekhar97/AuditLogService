namespace AuditLog.Application.AuditEvents.Verification;

public enum AuditChainVerificationViolation
{
    MissingHead,
    InvalidHead,
    InvalidGenesis,
    PositionGap,
    PreviousHashMismatch,
    EventHashMismatch,
    HeadMismatch,
    UnsupportedCanonicalizationVersion,
    InvalidEventData
}
