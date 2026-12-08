namespace BuildFlow.Identity.Domain.Users.Enums;

public enum UserStatus
{
    Active = 1,    // Works normally
    Inactive = 2,  // Deactivated
    Locked = 3     // Locked after failed sign-in attempts
}