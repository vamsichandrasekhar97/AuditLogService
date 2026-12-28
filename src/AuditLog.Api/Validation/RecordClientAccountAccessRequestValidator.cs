using AuditLog.Api.Controllers;

namespace AuditLog.Api.Validation;

public sealed class RecordClientAccountAccessRequestValidator
{
    public bool TryValidate(
        RecordClientAccountAccessRequest request,
        out IDictionary<string, string[]> validationErrors)
    {
        ArgumentNullException.ThrowIfNull(request);

        var errors = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        ValidateRequiredString(request.ActivityCategory, nameof(request.ActivityCategory), errors);
        ValidateRequiredString(request.AssertedActorId, nameof(request.AssertedActorId), errors);
        ValidateRequiredString(request.ClientId, nameof(request.ClientId), errors);
        ValidateRequiredString(request.AccountId, nameof(request.AccountId), errors);
        ValidateRequiredString(request.AccessOutcome, nameof(request.AccessOutcome), errors);

        if (request.CorrelationId is not null &&
            string.IsNullOrWhiteSpace(request.CorrelationId))
        {
            AddError(
                errors,
                nameof(request.CorrelationId),
                "Correlation ID must be non-empty when supplied.");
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
