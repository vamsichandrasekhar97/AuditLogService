using AuditLog.Api.Controllers;
using AuditLog.Api.DependencyInjection;
using AuditLog.Api.Services;
using AuditLog.Api.Validation;
using AuditLog.Application.AuditEvents.Append;
using AuditLog.Application.AuditEvents.ClientAccountAccess;
using AuditLog.Application.AuditEvents.Export;
using AuditLog.Application.AuditEvents.Query;
using AuditLog.Domain.AuditEvents;
using AuditLog.Infrastructure.Hashing;
using AuditLog.Infrastructure.Persistence;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AuditLog.IntegrationTests.Api;

public sealed class AuditEventsControllerTests
{
    [Fact]
    public async Task Query_FirstAndContinuationPages_UseProtectedBoundCursor()
    {
        var filters = new AuditEventQueryFilters(
            null,
            "account.read",
            "actor",
            "account",
            "a-1",
            null,
            null);
        var item = new AuditEventQueryItem(
            Guid.NewGuid(),
            "account.read",
            "actor",
            "account",
            "a-1",
            null,
            new DateTimeOffset(2026, 12, 28, 12, 0, 0, TimeSpan.Zero),
            1,
            new byte[32],
            new byte[32],
            1);
        var reader = new FakeAuditEventQueryReader(
            new AuditEventQueryResult([item], 3, 1),
            new AuditEventQueryResult([], 3, null));
        var controller = CreateController(reader);

        var firstResponse = await controller.Query(
            new AuditEventQueryRequest
            {
                EventType = "account.read",
                ActorId = "actor",
                ResourceType = "account",
                ResourceId = "a-1",
                PageSize = "1"
            },
            CancellationToken.None);

        var firstPage = Assert.IsType<AuditEventQueryResponse>(
            Assert.IsType<OkObjectResult>(firstResponse.Result).Value);
        Assert.Single(firstPage.Items);
        Assert.NotNull(firstPage.NextPageToken);

        var secondResponse = await controller.Query(
            new AuditEventQueryRequest
            {
                ContinuationToken = firstPage.NextPageToken
            },
            CancellationToken.None);

        var secondPage = Assert.IsType<AuditEventQueryResponse>(
            Assert.IsType<OkObjectResult>(secondResponse.Result).Value);
        Assert.Empty(secondPage.Items);
        Assert.Null(secondPage.NextPageToken);
        Assert.Equal(filters, reader.ReceivedQueries[0].Filters);
        Assert.Equal(1, reader.ReceivedQueries[0].PageSize);
        Assert.Equal(3, reader.ReceivedQueries[1].UpperBoundChainPosition);
        Assert.Equal(1, reader.ReceivedQueries[1].AfterChainPosition);
        Assert.Equal(filters, reader.ReceivedQueries[1].Filters);
    }

    [Theory]
    [InlineData("not-a-token")]
    [InlineData("")]
    public async Task Query_WithInvalidContinuationToken_ReturnsBadRequest(string token)
    {
        var controller = CreateController(
            new FakeAuditEventQueryReader());

        var action = await controller.Query(
            new AuditEventQueryRequest { ContinuationToken = token },
            CancellationToken.None);

        Assert.IsType<BadRequestObjectResult>(action.Result);
    }

    [Fact]
    public void AddAuditLogApiServices_ResolvesQueryAndAppendDependenciesWithoutDatabaseAccess()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddDbContext<AuditLogDbContext>(
            options => options.UseNpgsql("Host=127.0.0.1;Database=not_accessed"));
        services.AddAuditLogApiServices();

        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();

        Assert.IsType<QueryAuditEventsUseCase>(
            scope.ServiceProvider.GetRequiredService<QueryAuditEventsUseCase>());
        Assert.IsType<AppendAuditEventUseCase>(
            scope.ServiceProvider.GetRequiredService<AppendAuditEventUseCase>());
        Assert.IsType<RecordClientAccountAccessUseCase>(
            scope.ServiceProvider.GetRequiredService<RecordClientAccountAccessUseCase>());
        Assert.IsType<RecordClientAccountAccessRequestValidator>(
            scope.ServiceProvider.GetRequiredService<RecordClientAccountAccessRequestValidator>());
        Assert.IsType<AuditEventAppender>(
            scope.ServiceProvider.GetRequiredService<IAuditEventAppender>());
        Assert.IsType<ExportAuditEventsUseCase>(
            scope.ServiceProvider.GetRequiredService<ExportAuditEventsUseCase>());
        Assert.Same(
            TimeProvider.System,
            scope.ServiceProvider.GetRequiredService<TimeProvider>());
        Assert.IsType<AuditEventQueryReader>(
            scope.ServiceProvider.GetRequiredService<IAuditEventQueryReader>());
        Assert.IsType<AuditEventContinuationTokenProtector>(
            scope.ServiceProvider.GetRequiredService<IAuditEventContinuationTokenProtector>());
    }

    private static AuditEventsController CreateController(IAuditEventQueryReader queryReader)
    {
        var dataProtectionProvider = new EphemeralDataProtectionProvider();
        return new AuditEventsController(
            new AppendAuditEventUseCase(
                new UnusedAuditEventAppender(),
                TimeProvider.System),
            new AppendAuditEventRequestValidator(),
            new QueryAuditEventsUseCase(queryReader),
            new AuditEventQueryRequestValidator(),
            new AuditEventContinuationTokenProtector(dataProtectionProvider));
    }

    private sealed class UnusedAuditEventAppender : IAuditEventAppender
    {
        public Task<AuditEventAppendMetadata> AppendAsync(
            AuditEvent auditEvent,
            CancellationToken cancellationToken) =>
            throw new NotSupportedException("Append is not used by these query tests.");
    }

    private sealed class FakeAuditEventQueryReader(params AuditEventQueryResult[] results)
        : IAuditEventQueryReader
    {
        private int _callIndex;

        public List<AuditEventQuery> ReceivedQueries { get; } = [];

        public Task<AuditEventQueryResult> QueryAsync(
            AuditEventQuery query,
            CancellationToken cancellationToken)
        {
            ReceivedQueries.Add(query);
            return Task.FromResult(results[_callIndex++]);
        }
    }
}
