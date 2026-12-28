using System.Text;
using System.Text.Json;
using AuditLog.Domain.AuditEvents;
using AuditLog.Infrastructure.Hashing;
using Jcs.Net;

namespace AuditLog.UnitTests.Infrastructure.Hashing;

public class AuditEventHashCalculatorTests
{
    private static readonly DateTimeOffset Timestamp =
        new DateTimeOffset(2026, 12, 28, 12, 34, 56, TimeSpan.Zero).AddTicks(1_234_560);

    private static readonly byte[] PreviousHash = Enumerable.Range(0, 32)
        .Select(value => (byte)value)
        .ToArray();

    private readonly AuditEventHashCalculator _calculator =
        new(new AuditEventCanonicalizer());

    [Fact]
    public void GetCanonicalEnvelopeBytes_WithApprovedFields_ReturnsExactJcsBytes()
    {
        const string expected =
            """{"actorId":"user-123","canonicalizationVersion":1,"eventId":"00112233-4455-6677-8899-aabbccddeeff","eventType":"account.read","payload":{"action":"read","count":2},"previousHash":"000102030405060708090a0b0c0d0e0f101112131415161718191a1b1c1d1e1f","resourceId":"resource-456","resourceType":"account","timestamp":"2026-12-28T12:34:56.123456Z"}""";

        var actual = _calculator.GetCanonicalEnvelopeBytes(CreateEvent(), PreviousHash);

        Assert.Equal(Encoding.UTF8.GetBytes(expected), actual);
    }

    [Fact]
    public void GetCanonicalEnvelopeBytes_WithNullOptionalFields_WritesExplicitNulls()
    {
        const string expected =
            """{"actorId":"user-123","canonicalizationVersion":1,"eventId":"00112233-4455-6677-8899-aabbccddeeff","eventType":"account.read","payload":null,"previousHash":"000102030405060708090a0b0c0d0e0f101112131415161718191a1b1c1d1e1f","resourceId":null,"resourceType":null,"timestamp":"2026-12-28T12:34:56.123456Z"}""";

        var actual = _calculator.GetCanonicalEnvelopeBytes(
            CreateEvent(resourceType: null, resourceId: null, payloadJson: null),
            PreviousHash);

        Assert.Equal(Encoding.UTF8.GetBytes(expected), actual);
    }

    [Fact]
    public void ComputeHash_WithKnownEnvelope_ReturnsExpectedSha256Digest()
    {
        var actual = _calculator.ComputeHash(CreateEvent(), PreviousHash);
        var expected = Convert.FromHexString(
            "eba4e9d79a8a369d344c5ec92dbbaf2224393487aa101faef56b3ad87d61da6b");

        Assert.Equal(expected, actual);
        Assert.Equal(32, actual.Length);
    }

    [Fact]
    public void ComputeHash_WithIdenticalInputs_IsDeterministic()
    {
        var first = _calculator.ComputeHash(CreateEvent(), PreviousHash);
        var second = _calculator.ComputeHash(CreateEvent(), PreviousHash);

        Assert.Equal(first, second);
    }

    [Theory]
    [InlineData("eventId")]
    [InlineData("eventType")]
    [InlineData("actorId")]
    [InlineData("resourceType")]
    [InlineData("resourceId")]
    [InlineData("payload")]
    [InlineData("timestamp")]
    [InlineData("previousHash")]
    public void ComputeHash_WhenContractInputChanges_ChangesDigest(string input)
    {
        var originalEvent = CreateEvent();
        var changedEvent = originalEvent;
        var changedPreviousHash = PreviousHash.ToArray();
        switch (input)
        {
            case "eventId":
                changedEvent = CreateEvent(eventId: Guid.Parse("10112233-4455-6677-8899-aabbccddeeff"));
                break;
            case "eventType":
                changedEvent = CreateEvent(eventType: "account.write");
                break;
            case "actorId":
                changedEvent = CreateEvent(actorId: "user-456");
                break;
            case "resourceType":
                changedEvent = CreateEvent(resourceType: "profile");
                break;
            case "resourceId":
                changedEvent = CreateEvent(resourceId: "resource-789");
                break;
            case "payload":
                changedEvent = CreateEvent(payloadJson: """{"action":"write","count":2}""");
                break;
            case "timestamp":
                changedEvent = CreateEvent(timestamp: Timestamp.AddTicks(TimeSpan.TicksPerMicrosecond));
                break;
            case "previousHash":
                ChangeFirstByte(changedPreviousHash);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(input));
        }

        var originalHash = _calculator.ComputeHash(originalEvent, PreviousHash);
        var changedHash = _calculator.ComputeHash(
            changedEvent,
            input == "previousHash" ? changedPreviousHash : PreviousHash);

        Assert.NotEqual(originalHash, changedHash);
    }

    [Fact]
    public void GetCanonicalEnvelopeBytes_WithNullEvent_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            _calculator.GetCanonicalEnvelopeBytes(null!, PreviousHash));
    }

    [Fact]
    public void GetCanonicalEnvelopeBytes_WithNullPreviousHash_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            _calculator.GetCanonicalEnvelopeBytes(CreateEvent(), null!));
    }

    [Theory]
    [InlineData(31)]
    [InlineData(33)]
    public void GetCanonicalEnvelopeBytes_WithWrongPreviousHashLength_ThrowsArgumentException(
        int length)
    {
        Assert.Throws<ArgumentException>(() =>
            _calculator.GetCanonicalEnvelopeBytes(CreateEvent(), new byte[length]));
    }

    [Fact]
    public void GetCanonicalEnvelopeBytes_WithSubMicrosecondTimestamp_ThrowsArgumentException()
    {
        var auditEvent = CreateEvent(timestamp: Timestamp.AddTicks(1));

        Assert.Throws<ArgumentException>(() =>
            _calculator.GetCanonicalEnvelopeBytes(auditEvent, PreviousHash));
    }

    [Fact]
    public void GetCanonicalEnvelopeBytes_WithDuplicatePayloadProperty_PropagatesJcsException()
    {
        var auditEvent = CreateEvent(payloadJson: """{"value":1,"value":2}""");

        Assert.Throws<JcsException>(() =>
            _calculator.GetCanonicalEnvelopeBytes(auditEvent, PreviousHash));
    }

    [Fact]
    public void GetCanonicalEnvelopeBytes_WithUnsupportedPayloadNumber_PropagatesArgumentException()
    {
        var auditEvent = CreateEvent(payloadJson: """{"value":1e400}""");

        Assert.Throws<ArgumentException>(() =>
            _calculator.GetCanonicalEnvelopeBytes(auditEvent, PreviousHash));
    }

    private static byte[] ChangeFirstByte(byte[] hash)
    {
        hash[0] ^= 0xFF;
        return hash;
    }

    private static AuditEvent CreateEvent(
        Guid? eventId = null,
        string eventType = "account.read",
        string actorId = "user-123",
        string? resourceType = "account",
        string? resourceId = "resource-456",
        string? payloadJson = """{"count":2,"action":"read"}""",
        DateTimeOffset? timestamp = null)
    {
        JsonElement? payload = null;
        if (payloadJson is not null)
        {
            using var document = JsonDocument.Parse(payloadJson);
            payload = document.RootElement.Clone();
        }

        return AuditEvent.Create(
            eventId ?? Guid.Parse("00112233-4455-6677-8899-aabbccddeeff"),
            eventType,
            actorId,
            resourceType,
            resourceId,
            payload,
            timestamp ?? Timestamp);
    }
}
