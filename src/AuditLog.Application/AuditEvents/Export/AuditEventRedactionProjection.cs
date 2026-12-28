using System.Text.Json;
using System.Text.Json.Nodes;
using AuditLog.Application.AuditEvents.Query;

namespace AuditLog.Application.AuditEvents.Export;

public sealed class AuditEventRedactionProjection
{
    private readonly HashSet<string> _propertyNames;

    public AuditEventRedactionProjection(IReadOnlyCollection<string>? payloadPropertyNames)
    {
        _propertyNames = new HashSet<string>(
            payloadPropertyNames ?? Array.Empty<string>(),
            StringComparer.Ordinal);
    }

    public AuditEventExportItem Project(AuditEventQueryItem source)
    {
        ArgumentNullException.ThrowIfNull(source);

        var removedPropertyNames = new HashSet<string>(StringComparer.Ordinal);
        JsonElement? projectedPayload = source.Payload?.Clone();

        if (source.Payload.HasValue &&
            source.Payload.Value.ValueKind == JsonValueKind.Object &&
            _propertyNames.Count > 0)
        {
            var payloadNode = JsonNode.Parse(source.Payload.Value.GetRawText())
                ?? throw new InvalidOperationException("The event payload could not be projected.");
            RemoveSelectedProperties(payloadNode, removedPropertyNames);

            if (removedPropertyNames.Count > 0)
            {
                using var document = JsonDocument.Parse(payloadNode.ToJsonString());
                projectedPayload = document.RootElement.Clone();
            }
        }

        var projectedEvent = source with
        {
            Payload = projectedPayload,
            PreviousHash = source.PreviousHash.ToArray(),
            EventHash = source.EventHash.ToArray()
        };
        var redactedPropertyNames = removedPropertyNames
            .OrderBy(name => name, StringComparer.Ordinal)
            .ToArray();

        return new AuditEventExportItem(
            projectedEvent,
            redactedPropertyNames.Length > 0,
            redactedPropertyNames);
    }

    private void RemoveSelectedProperties(
        JsonNode node,
        ISet<string> removedPropertyNames)
    {
        if (node is JsonObject jsonObject)
        {
            foreach (var property in jsonObject.ToArray())
            {
                if (_propertyNames.Contains(property.Key))
                {
                    jsonObject.Remove(property.Key);
                    removedPropertyNames.Add(property.Key);
                }
                else if (property.Value is not null)
                {
                    RemoveSelectedProperties(property.Value, removedPropertyNames);
                }
            }
        }
        else if (node is JsonArray jsonArray)
        {
            foreach (var child in jsonArray)
            {
                if (child is not null)
                {
                    RemoveSelectedProperties(child, removedPropertyNames);
                }
            }
        }
    }
}
