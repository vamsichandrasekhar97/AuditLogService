using System.Text.Json;
using AuditLog.Domain.AuditEvents;
using AuditLog.Infrastructure.Hashing;
using AuditLog.Infrastructure.Persistence;
using AuditLog.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Xunit;

namespace AuditLog.IntegrationTests.Persistence;

[Collection("PostgreSQL integration tests")]
public sealed class AuditEventAppenderTests
{
    private static readonly DateTimeOffset MicrosecondAlignedTimestamp =
        new DateTimeOffset(2026, 12, 26, 12, 0, 0, TimeSpan.Zero).AddTicks(1_234_560);

    private const string DomainWhitespace =
        "\u0009\u000A\u000B\u000C\u000D\u0020\u0085\u00A0\u1680" +
        "\u2000\u2001\u2002\u2003\u2004\u2005\u2006\u2007\u2008\u2009\u200A" +
        "\u2028\u2029\u202F\u205F\u3000";

    private readonly PostgreSqlTestDatabaseFixture _fixture;

    public AuditEventAppenderTests(PostgreSqlTestDatabaseFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task AppendAsync_PersistsEventAndJsonbPayload()
    {
        using var document = JsonDocument.Parse("""{"action":"read","count":2}""");
        var auditEvent = CreateEvent(
            eventType: "account.read",
            actorId: "user-123",
            resourceType: "account",
            resourceId: "account-123",
            payload: document.RootElement);

        await using (var writeContext = _fixture.CreateDbContext())
        {
            var appender = CreateAppender(writeContext);
            await appender.AppendAsync(auditEvent, CancellationToken.None);
        }

        await using var readContext = _fixture.CreateDbContext();
        var persisted = await readContext.AuditEvents
            .AsNoTracking()
            .SingleAsync(record => record.EventId == auditEvent.EventId);

        Assert.Equal(auditEvent.EventId, persisted.EventId);
        Assert.Equal(auditEvent.EventType, persisted.EventType);
        Assert.Equal(auditEvent.ActorId, persisted.ActorId);
        Assert.Equal(auditEvent.ResourceType, persisted.ResourceType);
        Assert.Equal(auditEvent.ResourceId, persisted.ResourceId);
        Assert.Equal(MicrosecondAlignedTimestamp, persisted.Timestamp);
        Assert.Equal(TimeSpan.Zero, persisted.Timestamp.Offset);
        Assert.Equal(JsonValueKind.Object, persisted.Payload!.Value.ValueKind);
        Assert.Equal("read", persisted.Payload.Value.GetProperty("action").GetString());
        Assert.Equal(2, persisted.Payload.Value.GetProperty("count").GetInt32());
    }

    [Fact]
    public async Task AppendAsync_PersistsNullOptionalFields()
    {
        var auditEvent = CreateEvent();

        await using (var writeContext = _fixture.CreateDbContext())
        {
            await CreateAppender(writeContext)
                .AppendAsync(auditEvent, CancellationToken.None);
        }

        await using var readContext = _fixture.CreateDbContext();
        var persisted = await readContext.AuditEvents
            .AsNoTracking()
            .SingleAsync(record => record.EventId == auditEvent.EventId);

        Assert.Null(persisted.ResourceType);
        Assert.Null(persisted.ResourceId);
        Assert.Null(persisted.Payload);
    }

    [Fact]
    public async Task AppendAsync_WithDuplicateEventIdInFreshContext_FailsPrimaryKeyConstraint()
    {
        var auditEvent = CreateEvent();

        await using (var firstContext = _fixture.CreateDbContext())
        {
            await CreateAppender(firstContext)
                .AppendAsync(auditEvent, CancellationToken.None);
        }

        await using var duplicateContext = _fixture.CreateDbContext();
        var exception = await Assert.ThrowsAsync<DbUpdateException>(() =>
            CreateAppender(duplicateContext)
                .AppendAsync(auditEvent, CancellationToken.None));

        var postgresException = Assert.IsType<PostgresException>(exception.InnerException);
        Assert.Equal(PostgresErrorCodes.UniqueViolation, postgresException.SqlState);
    }

    [Fact]
    public async Task AppendAsync_WhenCancelledBeforeSave_DoesNotPersistEvent()
    {
        using var cancellationSource = new CancellationTokenSource();
        cancellationSource.Cancel();
        var auditEvent = CreateEvent();

        await using (var writeContext = _fixture.CreateDbContext())
        {
            await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
                CreateAppender(writeContext)
                    .AppendAsync(auditEvent, cancellationSource.Token));
        }

        await using var readContext = _fixture.CreateDbContext();
        Assert.False(await readContext.AuditEvents
            .AsNoTracking()
            .AnyAsync(record => record.EventId == auditEvent.EventId));
    }

    [Fact]
    public async Task SaveChangesAsync_WhenDatabaseIsUnavailable_PropagatesConnectionFailure()
    {
        var unavailableConnectionString = new NpgsqlConnectionStringBuilder
        {
            Host = "127.0.0.1",
            Port = 1,
            Database = "auditlog_unavailable_test",
            Username = "unavailable_test",
            Timeout = 2,
            CommandTimeout = 2,
            Pooling = false
        }.ConnectionString;

        var options = new DbContextOptionsBuilder<AuditLogDbContext>()
            .UseNpgsql(unavailableConnectionString)
            .Options;
        await using var dbContext = new AuditLogDbContext(options);

        var exception = await Record.ExceptionAsync(() =>
            CreateAppender(dbContext).AppendAsync(CreateEvent(), CancellationToken.None));

        Assert.NotNull(exception);
        var currentException = exception;
        var hasNpgsqlException = false;
        while (currentException is not null)
        {
            if (currentException is NpgsqlException)
            {
                hasNpgsqlException = true;
                break;
            }

            currentException = currentException.InnerException;
        }

        Assert.True(
            hasNpgsqlException,
            $"Expected a PostgreSQL connection failure but received: {exception}");
    }

    [Fact]
    public async Task DatabaseConstraints_RejectStringsContainingOnlyDomainWhitespace()
    {
        await AssertConstraintRejectsRecordAsync(new AuditEventRecord
        {
            EventId = Guid.NewGuid(),
            EventType = DomainWhitespace,
            ActorId = "actor-123",
            Timestamp = MicrosecondAlignedTimestamp
        });

        await AssertConstraintRejectsRecordAsync(new AuditEventRecord
        {
            EventId = Guid.NewGuid(),
            EventType = "account.read",
            ActorId = DomainWhitespace,
            Timestamp = MicrosecondAlignedTimestamp
        });
    }

    private async Task AssertConstraintRejectsRecordAsync(AuditEventRecord record)
    {
        await using var dbContext = _fixture.CreateDbContext();
        var head = await dbContext.AuditChainHeads
            .AsNoTracking()
            .SingleAsync(item => item.ChainKey == "global");
        record.ChainPosition = checked(head.LastChainPosition + 1);
        record.PreviousHash = head.LastHash.ToArray();
        record.EventHash = new byte[32];
        record.CanonicalizationVersion = AuditEventHashCalculator.CanonicalizationVersion;
        dbContext.AuditEvents.Add(record);

        await Assert.ThrowsAsync<DbUpdateException>(() => dbContext.SaveChangesAsync());
    }

    private static AuditEvent CreateEvent(
        Guid? eventId = null,
        string eventType = "account.read",
        string actorId = "user-123",
        string? resourceType = null,
        string? resourceId = null,
        JsonElement? payload = null)
    {
        return AuditEvent.Create(
            eventId ?? Guid.NewGuid(),
            eventType,
            actorId,
            resourceType,
            resourceId,
            payload,
            MicrosecondAlignedTimestamp);
    }

    private static AuditEventAppender CreateAppender(AuditLogDbContext dbContext) =>
        new(dbContext, new AuditEventHashCalculator(new AuditEventCanonicalizer()));
}
