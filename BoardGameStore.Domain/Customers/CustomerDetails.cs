using System.Net.Mail;

namespace BoardGameStore.Domain.Customers;

public sealed record CustomerDetails
{
    public string FirstName { get; }
    public string LastName { get; }
    public string Email { get; }
    public string? Phone { get; }

    public CustomerDetails(string firstName, string lastName, string email, string? phone = null)
    {
        FirstName = NormalizeRequired(firstName, nameof(firstName));
        LastName = NormalizeRequired(lastName, nameof(lastName));
        Email = NormalizeEmail(email);
        Phone = NormalizeOptional(phone);
    }

    private static string NormalizeRequired(string value, string parameterName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value, parameterName);
        return value.Trim();
    }

    private static string NormalizeEmail(string email)
    {
        var normalizedEmail = NormalizeRequired(email, nameof(email));

        try
        {
            var parsedEmail = new MailAddress(normalizedEmail);
            if (!string.Equals(parsedEmail.Address, normalizedEmail, StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException("Email address is invalid.", nameof(email));
            }
        }
        catch (FormatException exception)
        {
            throw new ArgumentException("Email address is invalid.", nameof(email), exception);
        }

        return normalizedEmail;
    }

    private static string? NormalizeOptional(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
