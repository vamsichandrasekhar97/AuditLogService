using AuditLog.Application.AuditEvents.Query;

namespace AuditLog.UnitTests.Application.AuditEvents.Query;

public sealed class QueryAuditEventsUseCaseTests
{
    [Fact]
    public async Task ExecuteAsync_ForwardsQueryAndCancellationToken()
    {
        using var cancellationSource = new CancellationTokenSource();
        var query = new AuditEventQuery(
            new AuditEventQueryFilters(
                null,
                "account.read",
                "actor",
                "account",
                "a-1",
                null,
                null),
            25,
            null,
            null);
        var expected = new AuditEventQueryResult([], 5, null);
        var reader = new FakeAuditEventQueryReader(expected);
        var useCase = new QueryAuditEventsUseCase(reader);

        var result = await useCase.ExecuteAsync(query, cancellationSource.Token);

        Assert.Same(query, reader.ReceivedQuery);
        Assert.Equal(cancellationSource.Token, reader.ReceivedCancellationToken);
        Assert.Same(expected, result);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(201)]
    public async Task ExecuteAsync_WithInvalidPageSize_RejectsBeforeReading(int pageSize)
    {
        var reader = new FakeAuditEventQueryReader(new AuditEventQueryResult([], 0, null));
        var useCase = new QueryAuditEventsUseCase(reader);
        var query = new AuditEventQuery(
            new AuditEventQueryFilters(null, null, null, null, null, null, null),
            pageSize,
            null,
            null);

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
            () => useCase.ExecuteAsync(query));

        Assert.Null(reader.ReceivedQuery);
    }

    private sealed class FakeAuditEventQueryReader(AuditEventQueryResult result)
        : IAuditEventQueryReader
    {
        public AuditEventQuery? ReceivedQuery { get; private set; }

        public CancellationToken ReceivedCancellationToken { get; private set; }

        public Task<AuditEventQueryResult> QueryAsync(
            AuditEventQuery query,
            CancellationToken cancellationToken)
        {
            ReceivedQuery = query;
            ReceivedCancellationToken = cancellationToken;
            return Task.FromResult(result);
        }
    }
}
