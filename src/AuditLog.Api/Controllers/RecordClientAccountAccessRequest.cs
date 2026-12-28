using System.ComponentModel;
using System.Text.Json.Serialization;

namespace AuditLog.Api.Controllers;

/// <summary>Request body for recording a client-account access audit event.</summary>
public sealed record RecordClientAccountAccessRequest
{
    public string? ActivityCategory { get; init; }

    /// <summary>
    /// Caller-asserted actor identifier. This endpoint does not authenticate or verify it.
    /// </summary>
    [Description("Caller-asserted actor identifier; this endpoint does not authenticate or verify it.")]
    [JsonPropertyName("assertedActorId")]
    public string? AssertedActorId { get; init; }

    public string? ClientId { get; init; }

    public string? AccountId { get; init; }

    public string? AccessOutcome { get; init; }

    public string? CorrelationId { get; init; }
}
