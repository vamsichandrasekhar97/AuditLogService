using AuditLog.Api.Controllers;

namespace AuditLog.Api.Validation;

public sealed class AppendAuditEventRequestValidator
{
    public bool TryValidate(
        AppendAuditEventRequest request,
        out IDictionary<string, string[]> validationErrors)
    {
        ArgumentNullException.ThrowIfNull(request);

        var errors = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        ValidateRequiredString(request.EventType, nameof(request.EventType), errors);
        ValidateRequiredString(request.ActorId, nameof(request.ActorId), errors);
        ValidateRequiredString(request.ResourceType, nameof(request.ResourceType), errors);
        ValidateRequiredString(request.ResourceId, nameof(request.ResourceId), errors);

        if (request.Payload.ValueKind is not System.Text.Json.JsonValueKind.Undefined and
            not System.Text.Json.JsonValueKind.Object)
        {
            AddError(
                errors,
                nameof(request.Payload),
                "Payload must be a JSON object when supplied.");
        }

        validationErrors = errors.ToDictionary(
            pair => pair.Key,
            pair => pair.Value.ToArray(),
            StringComparer.Ordinal);
        return validationErrors.Count == 0;
    }

    private static void ValidateRequiredString(
        string? value,
        string field,
        IDictionary<string, List<string>> errors)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            AddError(errors, field, "A non-empty value is required.");
        }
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
}
