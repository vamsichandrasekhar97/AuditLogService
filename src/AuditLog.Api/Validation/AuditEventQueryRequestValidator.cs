using System.Globalization;
using System.Text.RegularExpressions;
using AuditLog.Api.Controllers;
using AuditLog.Application.AuditEvents.Query;

namespace AuditLog.Api.Validation;

public sealed class AuditEventQueryRequestValidator
{
    private static readonly Regex TimestampPattern = new(
        @"\A\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}(?:\.\d{1,6})?(?:Z|[+-]\d{2}:\d{2})\z",
        RegexOptions.CultureInvariant | RegexOptions.Compiled);

    public bool TryCreateFirstPageQuery(
        AuditEventQueryRequest request,
        out AuditEventQuery query,
        out IDictionary<string, string[]> validationErrors)
    {
        ArgumentNullException.ThrowIfNull(request);

        var errors = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        if (request.ContinuationToken is not null)
        {
            AddError(
                errors,
                nameof(request.ContinuationToken),
                "A continuation token cannot be combined with filters or page size.");
        }

        var eventId = ParseEventId(request.EventId, errors);
        ValidateOptionalString(request.EventType, nameof(request.EventType), errors);
        ValidateOptionalString(request.ActorId, nameof(request.ActorId), errors);
        ValidateOptionalString(request.ResourceType, nameof(request.ResourceType), errors);
        ValidateOptionalString(request.ResourceId, nameof(request.ResourceId), errors);

        if ((request.ResourceType is null) != (request.ResourceId is null))
        {
            AddError(
                errors,
                nameof(request.ResourceType),
                "Resource type and resource ID must be supplied together.");
        }

        var timestampFrom = ParseTimestamp(
            request.TimestampFrom,
            nameof(request.TimestampFrom),
            errors);
        var timestampTo = ParseTimestamp(
            request.TimestampTo,
            nameof(request.TimestampTo),
            errors);

        if (timestampFrom.HasValue &&
            timestampTo.HasValue &&
            timestampFrom.Value >= timestampTo.Value)
        {
            AddError(
                errors,
                nameof(request.TimestampTo),
                "Timestamp to must be later than timestamp from.");
        }

        var pageSize = ParsePageSize(request.PageSize, errors);

        validationErrors = ToValidationErrors(errors);
        if (validationErrors.Count != 0)
        {
            query = null!;
            return false;
        }

        query = new AuditEventQuery(
            new AuditEventQueryFilters(
                eventId,
                request.EventType,
                request.ActorId,
                request.ResourceType,
                request.ResourceId,
                timestampFrom,
                timestampTo),
            pageSize,
            null,
            null);
        return true;
    }

    public bool TryValidateContinuationRequest(
        AuditEventQueryRequest request,
        out IDictionary<string, string[]> validationErrors)
    {
        ArgumentNullException.ThrowIfNull(request);

        var errors = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        if (string.IsNullOrWhiteSpace(request.ContinuationToken))
        {
            AddError(
                errors,
                nameof(request.ContinuationToken),
                "A non-empty continuation token is required.");
        }

        if (request.EventId is not null ||
            request.EventType is not null ||
            request.ActorId is not null ||
            request.ResourceType is not null ||
            request.ResourceId is not null ||
            request.TimestampFrom is not null ||
            request.TimestampTo is not null ||
            request.PageSize is not null)
        {
            AddError(
                errors,
                nameof(request.ContinuationToken),
                "A continuation token cannot be combined with filters or page size.");
        }

        validationErrors = ToValidationErrors(errors);
        return validationErrors.Count == 0;
    }

    private static Guid? ParseEventId(
        string? value,
        IDictionary<string, List<string>> errors)
    {
        if (value is null)
        {
            return null;
        }

        if (Guid.TryParse(value, out var eventId) && eventId != Guid.Empty)
        {
            return eventId;
        }

        AddError(
            errors,
            nameof(AuditEventQueryRequest.EventId),
            "Event ID must be a non-empty valid UUID.");
        return null;
    }

    private static DateTimeOffset? ParseTimestamp(
        string? value,
        string field,
        IDictionary<string, List<string>> errors)
    {
        if (value is null)
        {
            return null;
        }

        if (!TimestampPattern.IsMatch(value) ||
            !DateTimeOffset.TryParse(
                value,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var timestamp))
        {
            AddError(
                errors,
                field,
                "Timestamp must be RFC 3339 with an explicit offset and at most six fractional digits.");
            return null;
        }

        return timestamp.ToUniversalTime();
    }

    private static int ParsePageSize(
        string? value,
        IDictionary<string, List<string>> errors)
    {
        if (value is null)
        {
            return AuditEventQuery.DefaultPageSize;
        }

        if (!int.TryParse(
                value,
                NumberStyles.None,
                CultureInfo.InvariantCulture,
                out var pageSize) ||
            pageSize < 1 ||
            pageSize > AuditEventQuery.MaximumPageSize)
        {
            AddError(
                errors,
                nameof(AuditEventQueryRequest.PageSize),
                $"Page size must be an integer from 1 through {AuditEventQuery.MaximumPageSize}.");
            return AuditEventQuery.DefaultPageSize;
        }

        return pageSize;
    }

    private static void AddError(
        IDictionary<string, List<string>> errors,
        string field,
        string message)
    {
        if (!errors.TryGetValue(field, out var messages))
        {
            messages = [];
            errors.Add(field, messages);
        }

        messages.Add(message);
    }

    private static IDictionary<string, string[]> ToValidationErrors(
        IDictionary<string, List<string>> errors) =>
        errors.ToDictionary(
            pair => pair.Key,
            pair => pair.Value.ToArray(),
            StringComparer.Ordinal);

    private static void ValidateOptionalString(
        string? value,
        string field,
        IDictionary<string, List<string>> errors)
    {
        if (value is not null && string.IsNullOrWhiteSpace(value))
        {
            AddError(
                errors,
                field,
                "A supplied filter must not be empty or whitespace.");
        }
    }
}
