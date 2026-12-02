namespace BuildFlow.Identity.Domain.Users;

// Strongly typed identifier for a user.
public readonly record struct UserId(Guid Value)
{
    public static UserId New() => new(Guid.NewGuid());

    public override string ToString() => Value.ToString();
}