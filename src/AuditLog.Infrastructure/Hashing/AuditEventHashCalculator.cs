using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using AuditLog.Domain.AuditEvents;

namespace AuditLog.Infrastructure.Hashing;

public sealed class AuditEventHashCalculator
{
    public const short CanonicalizationVersion = 1;
    private const int HashLength = 32;

    private readonly AuditEventCanonicalizer _canonicalizer;

    public AuditEventHashCalculator(AuditEventCanonicalizer canonicalizer)
    {
        ArgumentNullException.ThrowIfNull(canonicalizer);
        _canonicalizer = canonicalizer;
    }

    public byte[] GetCanonicalEnvelopeBytes(AuditEvent auditEvent, byte[] previousHash)
    {
        ArgumentNullException.ThrowIfNull(auditEvent);
        ArgumentNullException.ThrowIfNull(previousHash);

        if (previousHash.Length != HashLength)
        {
            throw new ArgumentException(
                $"Previous hash must be exactly {HashLength} bytes.",
                nameof(previousHash));
        }

        if (auditEvent.Timestamp.Offset != TimeSpan.Zero ||
            auditEvent.Timestamp.Ticks % TimeSpan.TicksPerMicrosecond != 0)
        {
            throw new ArgumentException(
                "Audit event timestamp must be UTC and aligned to microsecond precision.",
                nameof(auditEvent));
        }

        using var stream = new MemoryStream();
        using (var writer = new Utf8JsonWriter(stream))
        {
            writer.WriteStartObject();
            writer.WriteString("eventId", auditEvent.EventId.ToString("D").ToLowerInvariant());
            writer.WriteString("eventType", auditEvent.EventType);
            writer.WriteString("actorId", auditEvent.ActorId);
            if (auditEvent.ResourceType is null)
            {
                writer.WriteNull("resourceType");
            }
            else
            {
                writer.WriteString("resourceType", auditEvent.ResourceType);
            }

            if (auditEvent.ResourceId is null)
            {
                writer.WriteNull("resourceId");
            }
            else
            {
                writer.WriteString("resourceId", auditEvent.ResourceId);
            }

            writer.WritePropertyName("payload");
            if (auditEvent.Payload.HasValue)
            {
                auditEvent.Payload.Value.WriteTo(writer);
            }
            else
            {
                writer.WriteNullValue();
            }

            writer.WriteString(
                "timestamp",
                auditEvent.Timestamp.ToString(
                    "yyyy-MM-dd'T'HH:mm:ss.ffffff'Z'",
                    CultureInfo.InvariantCulture));
            writer.WriteString("previousHash", Convert.ToHexString(previousHash).ToLowerInvariant());
            writer.WriteNumber("canonicalizationVersion", CanonicalizationVersion);
            writer.WriteEndObject();
        }

        using var document = JsonDocument.Parse(stream.ToArray());
        return _canonicalizer.CanonicalizeToUtf8(document.RootElement);
    }

    public byte[] ComputeHash(AuditEvent auditEvent, byte[] previousHash)
    {
        return SHA256.HashData(GetCanonicalEnvelopeBytes(auditEvent, previousHash));
    }
}
