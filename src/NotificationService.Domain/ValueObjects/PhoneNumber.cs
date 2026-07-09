using System.Text.RegularExpressions;
using NotificationService.Domain.Exceptions;

namespace NotificationService.Domain.ValueObjects;

public partial class PhoneNumber
{
    public string Value { get; }

    public PhoneNumber(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new NotificationDomainException("Phone number cannot be empty");

        var sanitized = Sanitize(value);

        if (!IsValid(sanitized))
            throw new NotificationDomainException($"Invalid phone number: {value}");

        Value = sanitized;
    }

    private static string Sanitize(string value) =>
        NonDigitRegex().Replace(value, "");

    private static bool IsValid(string value) =>
        value.Length >= 7 && value.Length <= 15;

    public override string ToString() => Value;

    public override bool Equals(object? obj)
    {
        if (obj is PhoneNumber other)
            return Value == other.Value;
        return false;
    }

    public override int GetHashCode() => Value.GetHashCode();

    [GeneratedRegex(@"\D")]
    private static partial Regex NonDigitRegex();
}
