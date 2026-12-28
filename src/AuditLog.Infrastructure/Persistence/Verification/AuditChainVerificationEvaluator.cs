using AuditLog.Application.AuditEvents.Verification;
using AuditLog.Domain.AuditEvents;
using AuditLog.Infrastructure.Hashing;
using AuditLog.Infrastructure.Persistence.Entities;
using Jcs.Net;

namespace AuditLog.Infrastructure.Persistence.Verification;

internal sealed class AuditChainVerificationEvaluator
{
    private const int HashLength = 32;
    private static readonly byte[] GenesisHash = new byte[HashLength];

    private readonly AuditEventHashCalculator _hashCalculator;

    internal AuditChainVerificationEvaluator(AuditEventHashCalculator hashCalculator)
    {
        ArgumentNullException.ThrowIfNull(hashCalculator);
        _hashCalculator = hashCalculator;
    }

    internal AuditChainVerificationResult Verify(
        IReadOnlyList<AuditEventRecord> events,
        IReadOnlyList<AuditChainHeadRecord> heads)
    {
        ArgumentNullException.ThrowIfNull(events);
        ArgumentNullException.ThrowIfNull(heads);

        if (heads.Count == 0)
        {
            return Invalid(
                0,
                null,
                null,
                AuditChainVerificationViolation.MissingHead);
        }

        if (heads.Count != 1)
        {
            return Invalid(
                0,
                null,
                null,
                AuditChainVerificationViolation.InvalidHead);
        }

        var head = heads[0];
        if (!string.Equals(
                head.ChainKey,
                AuditChainHeadStateValidator.GlobalChainKey,
                StringComparison.Ordinal) ||
            head.LastChainPosition < 0 ||
            head.LastHash is null ||
            head.LastHash.Length != HashLength)
        {
            return Invalid(
                0,
                head.LastChainPosition,
                null,
                AuditChainVerificationViolation.InvalidHead);
        }

        if (head.LastChainPosition == 0 && !head.LastHash.SequenceEqual(GenesisHash))
        {
            return Invalid(
                0,
                0,
                null,
                AuditChainVerificationViolation.InvalidGenesis);
        }

        long checkedEventCount = 0;
        long lastVerifiedPosition = 0;
        var expectedPreviousHash = GenesisHash;

        foreach (var auditRecord in events)
        {
            checkedEventCount = checked(checkedEventCount + 1);
            if (lastVerifiedPosition == long.MaxValue ||
                auditRecord.ChainPosition != lastVerifiedPosition + 1)
            {
                return Invalid(
                    checkedEventCount,
                    lastVerifiedPosition == long.MaxValue
                        ? null
                        : lastVerifiedPosition + 1,
                    null,
                    AuditChainVerificationViolation.PositionGap);
            }

            if (auditRecord.PreviousHash is null ||
                auditRecord.PreviousHash.Length != HashLength ||
                !auditRecord.PreviousHash.SequenceEqual(expectedPreviousHash))
            {
                return Invalid(
                    checkedEventCount,
                    auditRecord.ChainPosition,
                    auditRecord.EventId,
                    auditRecord.ChainPosition == 1
                        ? AuditChainVerificationViolation.InvalidGenesis
                        : AuditChainVerificationViolation.PreviousHashMismatch);
            }

            if (auditRecord.CanonicalizationVersion !=
                AuditEventHashCalculator.CanonicalizationVersion)
            {
                return Invalid(
                    checkedEventCount,
                    auditRecord.ChainPosition,
                    auditRecord.EventId,
                    AuditChainVerificationViolation.UnsupportedCanonicalizationVersion);
            }

            byte[] calculatedHash;
            try
            {
                var auditEvent = AuditEvent.Create(
                    auditRecord.EventId,
                    auditRecord.EventType,
                    auditRecord.ActorId,
                    auditRecord.ResourceType,
                    auditRecord.ResourceId,
                    auditRecord.Payload,
                    auditRecord.Timestamp);
                calculatedHash = _hashCalculator.ComputeHash(
                    auditEvent,
                    auditRecord.PreviousHash);
            }
            catch (Exception exception) when (
                exception is ArgumentException or JcsException or InvalidOperationException)
            {
                return Invalid(
                    checkedEventCount,
                    auditRecord.ChainPosition,
                    auditRecord.EventId,
                    AuditChainVerificationViolation.InvalidEventData);
            }

            if (auditRecord.EventHash is null ||
                auditRecord.EventHash.Length != HashLength ||
                !calculatedHash.SequenceEqual(auditRecord.EventHash))
            {
                return Invalid(
                    checkedEventCount,
                    auditRecord.ChainPosition,
                    auditRecord.EventId,
                    AuditChainVerificationViolation.EventHashMismatch);
            }

            expectedPreviousHash = auditRecord.EventHash;
            lastVerifiedPosition = auditRecord.ChainPosition;
        }

        if (head.LastChainPosition != lastVerifiedPosition ||
            !head.LastHash.SequenceEqual(expectedPreviousHash))
        {
            return Invalid(
                checkedEventCount,
                head.LastChainPosition,
                null,
                AuditChainVerificationViolation.HeadMismatch);
        }

        return new AuditChainVerificationResult(true, checkedEventCount, null);
    }

    private static AuditChainVerificationResult Invalid(
        long checkedEventCount,
        long? chainPosition,
        Guid? eventId,
        AuditChainVerificationViolation violation) =>
        new(
            false,
            checkedEventCount,
            new AuditChainInconsistency(chainPosition, eventId, violation));
}
