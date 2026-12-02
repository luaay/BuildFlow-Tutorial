using System.Text.RegularExpressions;
using BuildFlow.SharedKernel.Domain;
using FluentResults;

namespace BuildFlow.Identity.Domain.Users;

// Value Object for an email. Any Email that exists is valid by construction.
public sealed class Email : ValueObject
{
    // Simple, readable pattern, compiled once when the type is loaded.
    private static readonly Regex EmailRegex =
        new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

    public string Value { get; }

    // Private constructor: creation only through Create, after validation.
    private Email(string value)
    {
        Value = value;
    }

    public static Result<Email> Create(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return Result.Fail<Email>("Email is required.");

        var normalized = email.Trim().ToLowerInvariant();

        if (!EmailRegex.IsMatch(normalized))
            return Result.Fail<Email>("Email format is invalid.");

        return Result.Ok(new Email(normalized));
    }

    // The components that are compared: an email is identified by its value.
    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value;
}