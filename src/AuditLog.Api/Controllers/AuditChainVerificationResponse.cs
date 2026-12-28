namespace AuditLog.Api.Controllers;

/// <summary>Represents the outcome of full global audit-chain verification.</summary>
public sealed record AuditChainVerificationResponse(
    bool IsValid,
    long CheckedEventCount,
    AuditChainInconsistencyResponse? FirstInconsistency);

/// <summary>Identifies the first detected audit-chain inconsistency.</summary>
public sealed record AuditChainInconsistencyResponse(
    long? ChainPosition,
    Guid? EventId,
    string Violation);
