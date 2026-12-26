using System.Reflection;
using System.Text.Json;
using AuditLog.Domain.AuditEvents;

namespace AuditLog.UnitTests.Domain.AuditEvents;

public class AuditEventTests
{
    private static readonly Guid ValidEventId = Guid.NewGuid();
    private static readonly DateTimeOffset UtcTimestamp = new(2026, 12, 26, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Create_WithValidValues_CreatesAuditEvent()
    {
        using var document = JsonDocument.Parse("""{"action":"read"}""");
        var payload = document.RootElement;

        var auditEvent = CreateValidEvent(
            resourceType: "account",
            resourceId: "account-123",
            payload: payload);

        Assert.Equal(ValidEventId, auditEvent.EventId);
        Assert.Equal("account.read", auditEvent.EventType);
        Assert.Equal("user-123", auditEvent.ActorId);
        Assert.Equal("account", auditEvent.ResourceType);
        Assert.Equal("account-123", auditEvent.ResourceId);
        Assert.Equal("read", auditEvent.Payload!.Value.GetProperty("action").GetString());
        Assert.Equal(UtcTimestamp, auditEvent.Timestamp);
    }

    [Fact]
    public void Create_WithEmptyEventId_ThrowsArgumentException()
    {
        var exception = Assert.Throws<ArgumentException>(() => CreateValidEvent(eventId: Guid.Empty));

        Assert.Equal("eventId", exception.ParamName);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("\t")]
    public void Create_WithInvalidEventType_ThrowsArgumentException(string? eventType)
    {
        var exception = Assert.ThrowsAny<ArgumentException>(() => CreateValidEvent(eventType: eventType!));

        Assert.Equal("eventType", exception.ParamName);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("\t")]
    public void Create_WithInvalidActorId_ThrowsArgumentException(string? actorId)
    {
        var exception = Assert.ThrowsAny<ArgumentException>(() => CreateValidEvent(actorId: actorId!));

        Assert.Equal("actorId", exception.ParamName);
    }

    [Theory]
    [InlineData(null, "account-123")]
    [InlineData("account", null)]
    public void Create_WithOnlyOneResourceValue_ThrowsArgumentException(
        string? resourceType,
        string? resourceId)
    {
        Assert.Throws<ArgumentException>(() =>
            CreateValidEvent(resourceType: resourceType, resourceId: resourceId));
    }

    [Theory]
    [InlineData("", "account-123")]
    [InlineData(" ", "account-123")]
    [InlineData("account", "")]
    [InlineData("account", " ")]
    public void Create_WithBlankResourceValue_ThrowsArgumentException(
        string? resourceType,
        string? resourceId)
    {
        Assert.Throws<ArgumentException>(() =>
            CreateValidEvent(resourceType: resourceType, resourceId: resourceId));
    }

    [Fact]
    public void Create_WithBothResourceValuesAbsent_Succeeds()
    {
        var auditEvent = CreateValidEvent();

        Assert.Null(auditEvent.ResourceType);
        Assert.Null(auditEvent.ResourceId);
    }

    [Fact]
    public void Create_WithNullPayload_AcceptsEvent()
    {
        var auditEvent = CreateValidEvent(payload: null);

        Assert.Null(auditEvent.Payload);
    }

    [Fact]
    public void Create_WithObjectPayload_AcceptsPayload()
    {
        using var document = JsonDocument.Parse("""{"action":"read"}""");

        var auditEvent = CreateValidEvent(payload: document.RootElement);

        Assert.Equal(JsonValueKind.Object, auditEvent.Payload!.Value.ValueKind);
        Assert.Equal("read", auditEvent.Payload.Value.GetProperty("action").GetString());
    }

    [Fact]
    public void Create_WithPayload_RemainsReadableAfterSourceDocumentIsDisposed()
    {
        AuditEvent auditEvent;
        using (var document = JsonDocument.Parse("""{"action":"read"}"""))
        {
            auditEvent = CreateValidEvent(payload: document.RootElement);
        }

        Assert.Equal("read", auditEvent.Payload!.Value.GetProperty("action").GetString());
    }

    [Theory]
    [InlineData("[]")]
    [InlineData("42")]
    [InlineData("\"text\"")]
    [InlineData("null")]
    public void Create_WithNonObjectPayload_ThrowsArgumentException(string json)
    {
        using var document = JsonDocument.Parse(json);

        var exception = Assert.Throws<ArgumentException>(() =>
            CreateValidEvent(payload: document.RootElement));

        Assert.Equal("payload", exception.ParamName);
    }

    [Fact]
    public void Create_WithUninitializedPayload_ThrowsArgumentException()
    {
        var exception = Assert.Throws<ArgumentException>(() =>
            CreateValidEvent(payload: default(JsonElement)));

        Assert.Equal("payload", exception.ParamName);
    }

    [Fact]
    public void Create_WithUtcTimestamp_AcceptsTimestamp()
    {
        var auditEvent = CreateValidEvent(timestamp: UtcTimestamp);

        Assert.Equal(UtcTimestamp, auditEvent.Timestamp);
        Assert.Equal(TimeSpan.Zero, auditEvent.Timestamp.Offset);
    }

    [Fact]
    public void Create_WithNonZeroTimestampOffset_ThrowsArgumentException()
    {
        var nonUtcTimestamp = new DateTimeOffset(2026, 12, 26, 12, 0, 0, TimeSpan.FromHours(2));

        var exception = Assert.Throws<ArgumentException>(() =>
            CreateValidEvent(timestamp: nonUtcTimestamp));

        Assert.Equal("timestamp", exception.ParamName);
    }

    [Fact]
    public void AuditEvent_ExposesOnlyReadOnlyPropertiesAndNoPublicMutationMethods()
    {
        var properties = typeof(AuditEvent).GetProperties(BindingFlags.Instance | BindingFlags.Public);
        var publicInstanceMethods = typeof(AuditEvent)
            .GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly)
            .Where(method => !method.IsSpecialName);

        Assert.All(properties, property => Assert.Null(property.SetMethod));
        Assert.Empty(publicInstanceMethods);
        Assert.Empty(typeof(AuditEvent).GetConstructors(BindingFlags.Instance | BindingFlags.Public));
    }

    private static AuditEvent CreateValidEvent(
        Guid? eventId = null,
        string eventType = "account.read",
        string actorId = "user-123",
        string? resourceType = null,
        string? resourceId = null,
        JsonElement? payload = null,
        DateTimeOffset? timestamp = null)
    {
        return AuditEvent.Create(
            eventId ?? ValidEventId,
            eventType,
            actorId,
            resourceType,
            resourceId,
            payload,
            timestamp ?? UtcTimestamp);
    }
}
