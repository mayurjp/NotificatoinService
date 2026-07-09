using NotificationService.Domain.Exceptions;

namespace NotificationService.Domain.ValueObjects;

public class EmailAddress
{
    public string Value { get; }

    public EmailAddress(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || !value.Contains('@'))
            throw new NotificationDomainException($"Invalid email address: {value}");

        Value = value.Trim().ToLowerInvariant();
    }

    public override string ToString() => Value;

    public override bool Equals(object? obj)
    {
        if (obj is EmailAddress other)
            return Value == other.Value;
        return false;
    }

    public override int GetHashCode() => Value.GetHashCode();
}
