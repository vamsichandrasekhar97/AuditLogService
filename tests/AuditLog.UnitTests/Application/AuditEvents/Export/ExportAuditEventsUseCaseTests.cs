using System.Text.Json;
using AuditLog.Application.AuditEvents.Export;
using AuditLog.Application.AuditEvents.Query;

namespace AuditLog.UnitTests.Application.AuditEvents.Export;

public sealed class ExportAuditEventsUseCaseTests
{
    [Fact]
    public async Task ExecuteAsync_StreamsKeysetPagesWithOriginalIntegrityEvidence()
    {
        var firstItem = CreateItem(1, null);
        var secondItem = CreateItem(2, null);
        var reader = new FakeAuditEventQueryReader(
            new AuditEventQueryResult([firstItem], 3, 1),
            new AuditEventQueryResult([secondItem], 3, null));
        var useCase = new ExportAuditEventsUseCase(new QueryAuditEventsUseCase(reader));
        var exported = new List<AuditEventExportItem>();

        await foreach (var item in useCase.ExecuteAsync(
                           new AuditEventQueryFilters(null, null, null, null, null, null, null)))
        {
            exported.Add(item);
        }

        Assert.Equal(new long[] { 1, 2 }, exported.Select(item => item.Event.ChainPosition));
        Assert.All(exported, item =>
        {
            Assert.False(item.IsRedactedProjection);
            Assert.Empty(item.RedactedPayloadPropertyNames);
            Assert.Equal(Enumerable.Repeat((byte)0x11, 32), item.Event.PreviousHash);
            Assert.Equal(Enumerable.Repeat((byte)0x22, 32), item.Event.EventHash);
            Assert.Equal(1, item.Event.CanonicalizationVersion);
        });

        Assert.Equal(2, reader.ReceivedQueries.Count);
        Assert.Equal(AuditEventQuery.MaximumPageSize, reader.ReceivedQueries[0].PageSize);
        Assert.Null(reader.ReceivedQueries[0].AfterChainPosition);
        Assert.Null(reader.ReceivedQueries[0].UpperBoundChainPosition);
        Assert.Equal(1, reader.ReceivedQueries[1].AfterChainPosition);
        Assert.Equal(3, reader.ReceivedQueries[1].UpperBoundChainPosition);
    }

    [Fact]
    public void RedactionProjection_RemovesSelectedPayloadPropertiesWithoutChangingOriginalOrHashes()
    {
        using var payloadDocument = JsonDocument.Parse(
            """{"secret":"top","nested":{"secret":"inner","keep":1},"items":[{"secret":"array","keep":2},3]}""");
        var source = CreateItem(7, payloadDocument.RootElement);
        var projection = new AuditEventRedactionProjection(["secret"]);

        var result = projection.Project(source);
        var redactedPayload = result.Event.Payload!.Value;

        Assert.True(result.IsRedactedProjection);
        Assert.Equal(new[] { "secret" }, result.RedactedPayloadPropertyNames);
        Assert.False(redactedPayload.TryGetProperty("secret", out _));
        Assert.False(
            redactedPayload.GetProperty("nested").TryGetProperty("secret", out _));
        Assert.Equal(1, redactedPayload.GetProperty("nested").GetProperty("keep").GetInt32());
        var firstArrayItem = redactedPayload.GetProperty("items")[0];
        Assert.False(firstArrayItem.TryGetProperty("secret", out _));
        Assert.Equal(2, firstArrayItem.GetProperty("keep").GetInt32());
        Assert.Equal("top", source.Payload!.Value.GetProperty("secret").GetString());
        Assert.Equal("inner", source.Payload.Value.GetProperty("nested").GetProperty("secret").GetString());
        Assert.Equal(source.EventHash, result.Event.EventHash);
        Assert.Equal(source.PreviousHash, result.Event.PreviousHash);
        Assert.NotSame(source.EventHash, result.Event.EventHash);
        Assert.NotSame(source.PreviousHash, result.Event.PreviousHash);
        Assert.Equal(source.EventId, result.Event.EventId);
        Assert.Equal(source.ChainPosition, result.Event.ChainPosition);
    }

    private static AuditEventQueryItem CreateItem(long position, JsonElement? payload) =>
        new(
            Guid.NewGuid(),
            "account.read",
            "actor",
            "account",
            "account-1",
            payload?.Clone(),
            new DateTimeOffset(2026, 12, 28, 12, 0, 0, TimeSpan.Zero),
            position,
            Enumerable.Repeat((byte)0x11, 32).ToArray(),
            Enumerable.Repeat((byte)0x22, 32).ToArray(),
            1);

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
