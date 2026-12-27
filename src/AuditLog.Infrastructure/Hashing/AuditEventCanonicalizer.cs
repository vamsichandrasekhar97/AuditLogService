using System.Text.Json;
using Jcs.Net;

namespace AuditLog.Infrastructure.Hashing;

public sealed class AuditEventCanonicalizer
{
    private const int MaximumNestingDepth = 64;

    public byte[] CanonicalizeToUtf8(JsonElement element)
    {
        Validate(element, 0);

        return JsonCanonicalizer.CanonicalizeToUtf8(element);
    }

    private static void Validate(JsonElement element, int parentDepth)
    {
        var depth = parentDepth;
        if (element.ValueKind is JsonValueKind.Array or JsonValueKind.Object)
        {
            depth++;
            if (depth > MaximumNestingDepth)
            {
                throw new ArgumentException(
                    $"JSON nesting depth must not exceed {MaximumNestingDepth}.",
                    nameof(element));
            }
        }

        switch (element.ValueKind)
        {
            case JsonValueKind.Array:
                foreach (var item in element.EnumerateArray())
                {
                    Validate(item, depth);
                }

                break;
            case JsonValueKind.Object:
                foreach (var property in element.EnumerateObject())
                {
                    ValidateString(property.Name, nameof(element));
                    Validate(property.Value, depth);
                }

                break;
            case JsonValueKind.String:
                ValidateString(element.GetString()!, nameof(element));
                break;
            case JsonValueKind.Number:
                ValidateNumber(element);
                break;
        }
    }

    private static void ValidateString(string value, string parameterName)
    {
        if (value.Contains('\0'))
        {
            throw new ArgumentException(
                "JSON strings and property names must not contain U+0000.",
                parameterName);
        }
    }

    private static void ValidateNumber(JsonElement element)
    {
        if (!element.TryGetDouble(out var number) || !double.IsFinite(number))
        {
            throw new ArgumentException(
                "JSON numbers must be within the finite IEEE-754 binary64 range.",
                nameof(element));
        }

        if (number == 0 && BitConverter.DoubleToInt64Bits(number) < 0)
        {
            throw new ArgumentException(
                "Negative zero is not a supported JCS number.",
                nameof(element));
        }

        if (number == 0 && HasNonZeroSignificand(element.GetRawText()))
        {
            throw new ArgumentException(
                "A non-zero JSON number must not underflow to zero.",
                nameof(element));
        }
    }

    private static bool HasNonZeroSignificand(string number)
    {
        foreach (var character in number)
        {
            if (character is 'e' or 'E')
            {
                break;
            }

            if (character is >= '1' and <= '9')
            {
                return true;
            }
        }

        return false;
    }
}
