using System.Text.Json;
using AuditLog.Application.AuditEvents.Verification;
using AuditLog.Domain.AuditEvents;
using AuditLog.Infrastructure.Hashing;
using AuditLog.Infrastructure.Persistence;
using AuditLog.Infrastructure.Persistence.Entities;
using AuditLog.Infrastructure.Persistence.Verification;

namespace AuditLog.UnitTests.Infrastructure.Persistence.Verification;

public sealed class AuditChainVerificationEvaluatorTests
{
    private readonly AuditEventHashCalculator _calculator =
        new(new AuditEventCanonicalizer());

    private readonly AuditChainVerificationEvaluator _evaluator;

    public AuditChainVerificationEvaluatorTests()
    {
        _evaluator = new AuditChainVerificationEvaluator(_calculator);
    }

    [Fact]
    public void Verify_WithEmptyChainAndGenesisHead_IsValid()
    {
        var result = _evaluator.Verify(
            Array.Empty<AuditEventRecord>(),
            new[] { CreateHead(0, new byte[32]) });

        Assert.True(result.IsValid);
        Assert.Equal(0, result.CheckedEventCount);
        Assert.Null(result.FirstInconsistency);
    }

    [Fact]
    public void Verify_WithMultipleValidEvents_IsValid()
    {
        var events = CreateValidEvents(3);
        var lastEvent = events[^1];

        var result = _evaluator.Verify(
            events,
            new[] { CreateHead(lastEvent.ChainPosition, lastEvent.EventHash) });

        Assert.True(result.IsValid);
        Assert.Equal(3, result.CheckedEventCount);
        Assert.Null(result.FirstInconsistency);
    }

    [Theory]
    [InlineData(-1, 32, AuditChainVerificationViolation.InvalidHead)]
    [InlineData(0, 31, AuditChainVerificationViolation.InvalidHead)]
    [InlineData(0, 32, AuditChainVerificationViolation.InvalidGenesis)]
    public void Verify_WithInvalidHeadState_ReturnsIntegrityFailure(
        long position,
        int hashLength,
        AuditChainVerificationViolation expectedViolation)
    {
        var hash = new byte[hashLength];
        if (position == 0 && hashLength == 32)
        {
            hash[0] = 1;
        }

        var result = _evaluator.Verify(
            Array.Empty<AuditEventRecord>(),
            new[] { CreateHead(position, hash) });

        AssertViolation(result, expectedViolation);
    }

    [Fact]
    public void Verify_WithoutHead_ReturnsMissingHead()
    {
        var result = _evaluator.Verify(
            Array.Empty<AuditEventRecord>(),
            Array.Empty<AuditChainHeadRecord>());

        AssertViolation(result, AuditChainVerificationViolation.MissingHead);
    }

    [Fact]
    public void Verify_WithPositionGap_ReturnsFirstMissingPosition()
    {
        var events = CreateValidEvents(2);
        events[1].ChainPosition = 3;

        var result = _evaluator.Verify(events, new[] { ValidHead(events) });

        AssertViolation(result, AuditChainVerificationViolation.PositionGap);
        Assert.Equal(2, result.FirstInconsistency!.ChainPosition);
    }

    [Fact]
    public void Verify_WithPreviousHashMismatch_ReturnsFailure()
    {
        var events = CreateValidEvents(2);
        events[1].PreviousHash[0] ^= 0xFF;

        var result = _evaluator.Verify(events, new[] { ValidHead(events) });

        AssertViolation(result, AuditChainVerificationViolation.PreviousHashMismatch);
        Assert.Equal(events[1].EventId, result.FirstInconsistency!.EventId);
    }

    [Fact]
    public void Verify_WithEventHashMismatch_ReturnsFailure()
    {
        var events = CreateValidEvents(1);
        events[0].EventHash[0] ^= 0xFF;

        var result = _evaluator.Verify(events, new[] { ValidHead(events) });

        AssertViolation(result, AuditChainVerificationViolation.EventHashMismatch);
        Assert.Equal(events[0].EventId, result.FirstInconsistency!.EventId);
    }

    [Fact]
    public void Verify_WithUnsupportedCanonicalizationVersion_DoesNotUseV1Calculator()
    {
        var events = CreateValidEvents(1);
        events[0].CanonicalizationVersion = 2;

        var result = _evaluator.Verify(events, new[] { ValidHead(events) });

        AssertViolation(
            result,
            AuditChainVerificationViolation.UnsupportedCanonicalizationVersion);
        Assert.Equal(1, result.CheckedEventCount);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Verify_WhenFinalHeadDisagrees_ReturnsHeadMismatch(bool mismatchPosition)
    {
        var events = CreateValidEvents(1);
        var head = ValidHead(events);
        if (mismatchPosition)
        {
            head.LastChainPosition++;
        }
        else
        {
            head.LastHash[0] ^= 0xFF;
        }

        var result = _evaluator.Verify(events, new[] { head });

        AssertViolation(result, AuditChainVerificationViolation.HeadMismatch);
    }

    [Fact]
    public void Verify_ReportsOnlyTheFirstInconsistency()
    {
        var events = CreateValidEvents(2);
        var firstEventId = events[0].EventId;
        events[0].EventHash[0] ^= 0xFF;
        events[1].PreviousHash[0] ^= 0xFF;

        var result = _evaluator.Verify(events, new[] { ValidHead(events) });

        AssertViolation(result, AuditChainVerificationViolation.EventHashMismatch);
        Assert.Equal(firstEventId, result.FirstInconsistency!.EventId);
        Assert.Equal(1, result.CheckedEventCount);
    }

    [Fact]
    public void Verify_WithMalformedPersistedPayload_ReturnsInvalidEventData()
    {
        var events = CreateValidEvents(1);
        using var malformedPayload = JsonDocument.Parse("[]");
        events[0].Payload = malformedPayload.RootElement.Clone();

        var result = _evaluator.Verify(events, new[] { ValidHead(events) });

        AssertViolation(result, AuditChainVerificationViolation.InvalidEventData);
    }

    [Fact]
    public void Verify_WithInvalidFirstPreviousHash_ReportsInvalidGenesis()
    {
        var events = CreateValidEvents(1);
        events[0].PreviousHash[0] = 1;

        var result = _evaluator.Verify(events, new[] { ValidHead(events) });

        AssertViolation(result, AuditChainVerificationViolation.InvalidGenesis);
    }

    private List<AuditEventRecord> CreateValidEvents(int count)
    {
        var events = new List<AuditEventRecord>(count);
        var previousHash = new byte[32];

        for (var index = 1; index <= count; index++)
        {
            using var payloadDocument = JsonDocument.Parse("""{"index":1}""");
            var eventId = Guid.Parse($"00000000-0000-0000-0000-{index:000000000000}");
            var auditEvent = AuditEvent.Create(
                eventId,
                "account.read",
                "user-123",
                null,
                null,
                payloadDocument.RootElement,
                new DateTimeOffset(2026, 12, 28, 12, 0, index, TimeSpan.Zero));
            var eventHash = _calculator.ComputeHash(auditEvent, previousHash);
            events.Add(new AuditEventRecord
            {
                EventId = eventId,
                EventType = auditEvent.EventType,
                ActorId = auditEvent.ActorId,
                ResourceType = auditEvent.ResourceType,
                ResourceId = auditEvent.ResourceId,
                Payload = auditEvent.Payload,
                Timestamp = auditEvent.Timestamp,
                ChainPosition = index,
                PreviousHash = previousHash.ToArray(),
                EventHash = eventHash.ToArray(),
                CanonicalizationVersion = AuditEventHashCalculator.CanonicalizationVersion
            });
            previousHash = eventHash;
        }

        return events;
    }

    private static AuditChainHeadRecord ValidHead(IReadOnlyList<AuditEventRecord> events) =>
        events.Count == 0
            ? CreateHead(0, new byte[32])
            : CreateHead(events[^1].ChainPosition, events[^1].EventHash.ToArray());

    private static AuditChainHeadRecord CreateHead(long position, byte[] hash) =>
        new()
        {
            ChainKey = AuditChainHeadStateValidator.GlobalChainKey,
            LastChainPosition = position,
            LastHash = hash
        };

    private static void AssertViolation(
        AuditChainVerificationResult result,
        AuditChainVerificationViolation violation)
    {
        Assert.False(result.IsValid);
        Assert.NotNull(result.FirstInconsistency);
        Assert.Equal(violation, result.FirstInconsistency.Violation);
    }
}
