using System.Net.Mail;

namespace CA.Domain.ValueObjects;

/// <summary>
/// Normalized email value object used as the account lookup key.
/// </summary>
public sealed record Email
{
    private Email(string value)
    {
        Value = value;
        NormalizedValue = value.ToUpperInvariant();
    }

    public string Value { get; }

    public string NormalizedValue { get; }

    public static bool IsValid(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        try
        {
            var address = new MailAddress(value.Trim());
            return address.Address.Equals(value.Trim(), StringComparison.OrdinalIgnoreCase);
        }
        catch (FormatException)
        {
            return false;
        }
    }

    public static Email Create(string value)
    {
        if (!IsValid(value))
        {
            throw new ArgumentException("Email address is not valid.", nameof(value));
        }

        return new Email(value.Trim().ToLowerInvariant());
    }

    public override string ToString() => Value;
}
