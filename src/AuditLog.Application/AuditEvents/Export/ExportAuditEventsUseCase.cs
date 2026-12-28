using System.Runtime.CompilerServices;
using AuditLog.Application.AuditEvents.Query;

namespace AuditLog.Application.AuditEvents.Export;

public sealed class ExportAuditEventsUseCase
{
    private readonly QueryAuditEventsUseCase _queryUseCase;

    public ExportAuditEventsUseCase(QueryAuditEventsUseCase queryUseCase)
    {
        ArgumentNullException.ThrowIfNull(queryUseCase);
        _queryUseCase = queryUseCase;
    }

    public async IAsyncEnumerable<AuditEventExportItem> ExecuteAsync(
        AuditEventQueryFilters filters,
        IReadOnlyCollection<string>? payloadPropertyNamesToRedact = null,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(filters);

        var projection = new AuditEventRedactionProjection(payloadPropertyNamesToRedact);
        var query = new AuditEventQuery(
            filters,
            AuditEventQuery.MaximumPageSize,
            null,
            null);

        while (true)
        {
            var page = await _queryUseCase.ExecuteAsync(query, cancellationToken);
            foreach (var item in page.Items)
            {
                cancellationToken.ThrowIfCancellationRequested();
                yield return projection.Project(item);
            }

            if (!page.NextAfterChainPosition.HasValue)
            {
                yield break;
            }

            query = new AuditEventQuery(
                filters,
                AuditEventQuery.MaximumPageSize,
                page.NextAfterChainPosition,
                page.UpperBoundChainPosition);
        }
    }
}
