# Episode 18 — Practical Implementation
## User Roles and Statuses: UserRole and UserStatus

**Implementation Target:** `BuildFlow-Tutorial`  
**Final Comparison:** `BuildFlow-V3` (Read-Only)  
**Documentation path:** `docs/code/episode-18.md`

This practical episode adds the two closed sets of values that describe a user: the role, which defines what the user is allowed to do, and the status, which defines the user's operational state. Both are enums, in the same style as the tenant enums.

`BuildFlow-V3` is the final implementation and must never be modified.

## 📍 Code Checkpoints

- **Starting point:** the end of Episode 17, the commit titled `feat: feat: complete Episode 17 implementation ok`.
- **End point:** the commit titled `feat: add UserRole and UserStatus enums`, which contains the complete code of this episode.

---

> **Implementation rule:** Follow the decisions, paths, and code specified for this episode. Do not introduce additional entities, roles, statuses, properties, packages, or features.

---

## 🎯 What We Will Implement

1. Decide between a role enum and a full permissions system.
2. Create `UserRole` with five roles.
3. Create `UserStatus` with three statuses.
4. Build the tutorial solution to verify the result.

The central design principle is:

> **Choose the simplest model that satisfies the requirement, and know when it stops being enough.**

---

## Part 0 — Inspect the Existing Tutorial Project

Before making any changes, inspect the current state of `BuildFlow-Tutorial`.

**Important:** Do not recreate files that already exist.

### Step 1. Confirm the Repository

Open PowerShell at the root of `BuildFlow-Tutorial` and run:

```powershell
git status --short
```

Confirm that you are working in `BuildFlow-Tutorial`, not in the `BuildFlow-V3` checkout, and that the working tree is clean.

### Step 2. Verify the Existing Identity Files

The following files should already exist:

```text
src/Modules/Identity/BuildFlow.Identity.Domain/
├── Tenants/
│   ├── Enums/
│   │   ├── TenantStatus.cs
│   │   └── TenantPlan.cs
│   └── ...
└── Users/
    ├── UserId.cs
    └── Email.cs
```

These files were introduced in previous episodes. Inspect them, but do not change them.

### Step 3. Build Before You Start

Run the build once before writing any code, so that any later error is known to come from this episode:

```powershell
dotnet build .\BuildFlow-Tutorial.sln
```

Continue only if the build succeeds.

Do not modify `BuildFlow-V3`.

---

## Part 1 — Decide How to Model User Roles

A user needs a role that defines what the user can do. There are two schools:

| Approach | What it means |
|---|---|
| Role enum | Each user has one role from a fixed set |
| Roles and permissions model | A roles table, a permissions table, and a link between them, so each role is built from fine-grained permissions that can be customized per tenant |

### Decision for BuildFlow

We use a **role enum**.

For a system with fixed, well-known roles, an enum is simple and clear, and adding a full permissions system would be unnecessary complexity. If tenants later needed custom roles or fine-grained permissions, the move would be to a roles-and-permissions model with a many-to-many link.

What matters most is knowing the limits of the simple model and when to move beyond it.

### Scope of this episode

This episode creates only the two enums. It does **not** create the `User` entity and does **not** add a role or status property anywhere. Those belong to the subsequent episodes.

---

## Part 2 — Create UserRole

### Step 1. Create the Enums Directory

Create the following directory if it does not already exist:

```text
src/Modules/Identity/BuildFlow.Identity.Domain/Users/Enums/
```

### Step 2. Create UserRole.cs

Create:

```text
src/Modules/Identity/BuildFlow.Identity.Domain/Users/Enums/UserRole.cs
```

Copy and paste:

```csharp
namespace BuildFlow.Identity.Domain.Users.Enums;

public enum UserRole
{
    Owner = 1,    // Tenant owner: full access, including billing
    Admin = 2,    // Administrator: everything except billing
    Manager = 3,  // Manages projects and documents
    Member = 4,   // Read and write on their own projects
    Viewer = 5    // Read-only
}
```

### Step 3. Understand the Implementation

The five roles form a realistic hierarchy from the most to the least privileged.

Note the distinction between `Owner` and `Admin`: the owner has everything, including billing, while the admin has everything except billing. This separates **financial responsibility** from **technical administration**, which is how real permission models work.

Values start at `1`, not `0`, so the default value of an enum (`0`) is not a valid role and reveals errors instead of hiding them. The values are explicit so they stay stable when stored or sent as integers.

**Important:** Do not add roles or helper methods.

---

## Part 3 — Create UserStatus

### Step 1. Create UserStatus.cs

Create:

```text
src/Modules/Identity/BuildFlow.Identity.Domain/Users/Enums/UserStatus.cs
```

Copy and paste:

```csharp
namespace BuildFlow.Identity.Domain.Users.Enums;

public enum UserStatus
{
    Active = 1,    // Works normally
    Inactive = 2,  // Deactivated
    Locked = 3     // Locked after failed sign-in attempts
}
```

### Step 2. Understand the Implementation

`Active` and `Inactive` describe whether the user can work. `Locked` is a security protection.

Locking an account after repeated failed sign-in attempts protects against password-guessing attacks, where an attacker tries many passwords until one works. Having this status in the model from the beginning makes the lockout logic possible later, and shows security awareness built into the design rather than added afterward.

The same rules apply as for roles: values start at `1` and are explicit.

**Important:** Do not add statuses or any lockout logic in this episode. The enum only defines the possible states.

---

## Part 4 — Engineering Tip: The Project File Is the Source of Truth

While working, you may meet a confusing situation: the IDE builds successfully, but the command-line build fails with a missing-package error.

### Why it happens

If you add a package from the command line while the IDE has an old copy of the project file open, the IDE may later write its old copy over your change and erase the package reference. The IDE builds from its cache, while the command line reads the file on disk.

### The rule

The project file on disk and the command-line build are the source of truth, not the IDE's cache or the Solution Explorer tree.

1. Run commands that modify a project file, such as adding a package or a reference, while the IDE is closed, or accept the reload prompt immediately.
2. After any package change, run the build from the command line to confirm it.

Normal work, meaning writing code in files and saving them, is safe and does not cause this. The problem is limited to command-line edits of the project file while the IDE holds an old copy.

This episode adds no package, so no project file changes are expected.

---

## Part 5 — Verify the Structure

The relevant Identity Domain structure should now resemble:

```text
BuildFlow.Identity.Domain/
├── BuildFlow.Identity.Domain.csproj
├── Tenants/
│   └── ...
└── Users/
    ├── Enums/
    │   ├── UserRole.cs
    │   └── UserStatus.cs
    ├── UserId.cs
    └── Email.cs
```

The enums live under `Users/Enums`, in parallel with `Tenants/Enums`.

Do not create the `User` entity, events, repositories, or tests in this episode.

---

## Part 6 — Final Verification

Before building the solution, verify the following.

### UserRole

- [ ] `Users/Enums/UserRole.cs` exists in the correct folder.
- [ ] The namespace is `BuildFlow.Identity.Domain.Users.Enums`.
- [ ] It contains exactly five roles: `Owner = 1`, `Admin = 2`, `Manager = 3`, `Member = 4`, `Viewer = 5`.

### UserStatus

- [ ] `Users/Enums/UserStatus.cs` exists in the correct folder.
- [ ] The namespace is `BuildFlow.Identity.Domain.Users.Enums`.
- [ ] It contains exactly three statuses: `Active = 1`, `Inactive = 2`, `Locked = 3`.

### Scope

- [ ] No `User` entity was created.
- [ ] No package was added.
- [ ] No existing file was modified.
- [ ] `BuildFlow-V3` was not modified.

---

## Part 7 — Build the Tutorial Solution

After completing the implementation and verification, open PowerShell at the root of `BuildFlow-Tutorial`.

Run:

```powershell
dotnet build .\BuildFlow-Tutorial.sln
```

Expected result:

```text
Build succeeded.
```

If the build fails, inspect the compiler output before continuing.

Pay particular attention to:

- The namespace in each enum file.
- The folder path under `Users/Enums`.

**Important:** Build `BuildFlow-Tutorial.sln`, not `BuildFlow-V3.sln`.

A successful build confirms compilation. It does not replace the architectural verification checklist.

Do not report a successful build unless the command actually succeeds in the local tutorial checkout.

---

## Part 8 — Commands Used

Run these commands from the root of `BuildFlow-Tutorial`.

### Check the working tree

```powershell
git status --short
```

### Create the Enums folder if needed

```powershell
New-Item -ItemType Directory -Force "src\Modules\Identity\BuildFlow.Identity.Domain\Users\Enums"
```

### Build the tutorial solution

```powershell
dotnet build .\BuildFlow-Tutorial.sln
```

The source files `UserRole.cs` and `UserStatus.cs` must also be created with the complete code in Part 2 and Part 3.

No package installation and no new project creation are required for this implementation.

---

## ⚡ Quick Build — For Those in a Hurry

**Prerequisite:** The build succeeds before you start, and `Users/UserId.cs` and `Users/Email.cs` exist.

### Step 1 — Create the Enums Folder

```powershell
New-Item -ItemType Directory -Force "src\Modules\Identity\BuildFlow.Identity.Domain\Users\Enums"
```

### Step 2 — Create UserRole.cs

**Path:** `src/Modules/Identity/BuildFlow.Identity.Domain/Users/Enums/UserRole.cs`

```csharp
namespace BuildFlow.Identity.Domain.Users.Enums;

public enum UserRole
{
    Owner = 1,    // Tenant owner: full access, including billing
    Admin = 2,    // Administrator: everything except billing
    Manager = 3,  // Manages projects and documents
    Member = 4,   // Read and write on their own projects
    Viewer = 5    // Read-only
}
```

### Step 3 — Create UserStatus.cs

**Path:** `src/Modules/Identity/BuildFlow.Identity.Domain/Users/Enums/UserStatus.cs`

```csharp
namespace BuildFlow.Identity.Domain.Users.Enums;

public enum UserStatus
{
    Active = 1,    // Works normally
    Inactive = 2,  // Deactivated
    Locked = 3     // Locked after failed sign-in attempts
}
```

### Step 4 — Build

```powershell
dotnet build .\BuildFlow-Tutorial.sln
```

---

## Part 9 — Commit Information

The documentation and implementation must be committed separately when appropriate.

**Start Commit:** the commit titled `feat: add UserId and Email value object` — the code of Episode 17 is the starting point of this episode.

**End Commit:** the implementation commit created after this episode is complete and the solution builds. Its message is:

```text
feat: add UserRole and UserStatus enums
```

The code at this commit is the final code of Episode 18.

**Suggested documentation commit message:**

```text
docs: add Episode 18 practical implementation guide
```

Do not claim that a commit exists in your local repository until you have created it.

### Documentation-only Git commands

If you are committing only this documentation file:

```powershell
git add docs/code/episode-18.md
git commit -m "docs: add Episode 18 practical implementation guide"
git push
```

Do not stage unrelated application changes.

---

## Episode Summary

In this episode, we completed the building blocks that describe a user's authority and state.

We have:

1. Chosen a role enum over a full permissions system, because it matches the requirement of fixed, well-known roles.
2. Created `UserRole` with five roles that separate financial responsibility from technical administration.
3. Created `UserStatus` with a `Locked` status as a security protection from the start.
4. Learned that the project file on disk and the command-line build are the source of truth.

The episode does not create the `User` entity, role assignment, lockout logic, or any additional status. Those belong to the subsequent episodes.

The central takeaway:

> **Choose the simplest model that satisfies the requirement, and know when it stops being enough.**
