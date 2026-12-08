namespace BuildFlow.Identity.Domain.Users.Enums;

public enum UserRole
{
    Owner = 1,    // Tenant owner: full access, including billing
    Admin = 2,    // Administrator: everything except billing
    Manager = 3,  // Manages projects and documents
    Member = 4,   // Read and write on their own projects
    Viewer = 5    // Read-only
}