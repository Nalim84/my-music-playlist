using MMP.Domain.Exceptions;
using System.Text.RegularExpressions;

namespace MMP.Domain.Entities;

public partial class User
{
    private User() { } 

    public User(string email, string displayName, string passwordHash)
    {
        Id = Guid.NewGuid();
        Email = NormalizeEmail(email);
        DisplayName = Require(displayName, "display name");
        PasswordHash = Require(passwordHash, "password hash");
        CreatedAtUtc = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }
    public string Email { get; private set; } = null!;
    public string DisplayName { get; private set; } = null!;
    public string PasswordHash { get; private set; } = null!;
    public DateTime CreatedAtUtc { get; private set; }

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
    private static partial Regex EmailPattern();

    private static string NormalizeEmail(string email)
    {
        var normalized = email?.Trim().ToLowerInvariant() ?? string.Empty;

        return EmailPattern().IsMatch(normalized)
            ? normalized
            : throw new InvalidUserException($"'{email}' is not a valid e-mail address.");
    }

    private static string Require(string value, string field) =>
        string.IsNullOrWhiteSpace(value) ? throw new InvalidUserException($"User {field} is required.")
            : value.Trim();
}
