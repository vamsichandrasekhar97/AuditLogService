using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
using AuditLog.Application.AuditEvents.Query;
using Microsoft.AspNetCore.DataProtection;

namespace AuditLog.Api.Services;

public sealed class AuditEventContinuationTokenProtector
    : IAuditEventContinuationTokenProtector
{
    private const int TokenVersion = 1;
    private const string Purpose = "AuditLog.AuditEventQuery.ContinuationToken.v1";

    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = false,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow
    };

    private readonly IDataProtector _protector;

    public AuditEventContinuationTokenProtector(IDataProtectionProvider provider)
    {
        ArgumentNullException.ThrowIfNull(provider);
        _protector = provider.CreateProtector(Purpose);
    }

    public string Protect(AuditEventQuery query)
    {
        ArgumentNullException.ThrowIfNull(query);

        if (!IsValidCursor(
                query.Filters,
                query.PageSize,
                query.UpperBoundChainPosition,
                query.AfterChainPosition))
        {
            throw new ArgumentException("The continuation cursor is invalid.", nameof(query));
        }

        var payload = new ContinuationTokenPayload
        {
            Version = TokenVersion,
            Filters = query.Filters,
            PageSize = query.PageSize,
            UpperBoundChainPosition = query.UpperBoundChainPosition!.Value,
            AfterChainPosition = query.AfterChainPosition!.Value
        };

        return _protector.Protect(JsonSerializer.Serialize(payload, SerializerOptions));
    }

    public bool TryUnprotect(string token, out AuditEventQuery? query)
    {
        query = null;
        if (string.IsNullOrWhiteSpace(token))
        {
            return false;
        }

        try
        {
            var json = _protector.Unprotect(token);
            var payload = JsonSerializer.Deserialize<ContinuationTokenPayload>(
                json,
                SerializerOptions);

            if (payload is null ||
                payload.Version != TokenVersion ||
                !IsValidCursor(
                    payload.Filters,
                    payload.PageSize,
                    payload.UpperBoundChainPosition,
                    payload.AfterChainPosition))
            {
                return false;
            }

            query = new AuditEventQuery(
                payload.Filters,
                payload.PageSize,
                payload.AfterChainPosition,
                payload.UpperBoundChainPosition);
            return true;
        }
        catch (CryptographicException)
        {
            return false;
        }
        catch (JsonException)
        {
            return false;
        }
    }

    private static bool IsValidCursor(
        AuditEventQueryFilters? filters,
        int pageSize,
        long? upperBoundChainPosition,
        long? afterChainPosition)
    {
        return filters is not null &&
               pageSize is >= 1 and <= AuditEventQuery.MaximumPageSize &&
               upperBoundChainPosition is >= 2 &&
               afterChainPosition is >= 1 &&
               afterChainPosition.Value < upperBoundChainPosition.Value &&
               IsValidFilters(filters);
    }

    private static bool IsValidFilters(AuditEventQueryFilters filters)
    {
        return filters.EventId != Guid.Empty &&
               IsNotBlank(filters.EventType) &&
               IsNotBlank(filters.ActorId) &&
               IsNotBlank(filters.ResourceType) &&
               IsNotBlank(filters.ResourceId) &&
               (filters.ResourceType is null) == (filters.ResourceId is null) &&
               IsUtc(filters.TimestampFrom) &&
               IsUtc(filters.TimestampTo) &&
               (!filters.TimestampFrom.HasValue ||
                !filters.TimestampTo.HasValue ||
                filters.TimestampFrom.Value < filters.TimestampTo.Value);
    }

    private static bool IsNotBlank(string? value) =>
        value is null || !string.IsNullOrWhiteSpace(value);

    private static bool IsUtc(DateTimeOffset? value) =>
        !value.HasValue || value.Value.Offset == TimeSpan.Zero;

    private sealed record ContinuationTokenPayload
    {
        public required int Version { get; init; }

        public required AuditEventQueryFilters Filters { get; init; }

        public required int PageSize { get; init; }

        public required long UpperBoundChainPosition { get; init; }

        public required long AfterChainPosition { get; init; }
    }
}
