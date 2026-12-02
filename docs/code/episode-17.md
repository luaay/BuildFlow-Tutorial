# Episode 17 — Practical Implementation
## Aggregate References and the First Value Object: UserId and Email

**Implementation Target:** `BuildFlow-Tutorial`  
**Final Comparison:** `BuildFlow-V3` (Read-Only)  
**Documentation path:** `docs/code/episode-17.md`

This practical episode starts the User aggregate's building blocks in the Identity module. We create the strongly typed `UserId`, add the Result library to the domain project, and build the first real Value Object in the project: `Email`.

`BuildFlow-V3` is the final implementation and must never be modified.

## 📍 Code Checkpoints

- **Starting point:** the end of Episode 16, commit [`feat: complete Episode 16 implementation`](https://github.com/luaay/BuildFlow-Tutorial/commit/19c756ea41a05b6d9c69e6b10ef394819e705481). You can check out this commit and begin from it.
- **End point:** the commit titled `feat: add UserId and Email value object`, which contains the complete code of this episode.

---

> **Implementation rule:** Follow the decisions, paths, and code specified for this episode. Do not introduce additional entities, properties, validation rules, packages, or features.

---

## 🎯 What We Will Implement

1. Apply the decision that aggregates reference each other **by identity, not by object**.
2. Create the strongly typed `UserId`.
3. Add the `FluentResults` package to `BuildFlow.Identity.Domain`.
4. Create `Email` as a Value Object with a private constructor and a factory method that returns a `Result<Email>`.
5. Build the tutorial solution to verify the result.

The central design principle is:

> **Reference other aggregates by identity, and model values that carry rules as Value Objects, so an invalid value cannot exist.**

---

## Part 0 — Inspect the Existing Tutorial Project

Before making any changes, inspect the current state of `BuildFlow-Tutorial`.

**Important:** Do not recreate files that already exist.

### Step 1. Confirm the Repository

Open PowerShell at the root of `BuildFlow-Tutorial` and run:

```powershell
git status --short
```

Confirm that you are working in `BuildFlow-Tutorial`, not in the `BuildFlow-V3` checkout.

### Step 2. Verify the Existing Identity Files

The following files should already exist:

```text
src/Modules/Identity/BuildFlow.Identity.Domain/
└── Tenants/
    ├── Enums/
    │   ├── TenantStatus.cs
    │   └── TenantPlan.cs
    ├── Events/
    │   ├── TenantCreatedEvent.cs
    │   └── TenantSuspendedEvent.cs
    ├── TenantId.cs
    └── Tenant.cs
```

These files were introduced in previous episodes. Inspect them, but do not change them.

### Step 3. Verify the ValueObject Prerequisite

The implementation of `Email` depends on the shared `ValueObject` base class in the SharedKernel:

```text
src/SharedKernel/Domain/ValueObject.cs
```

Open the file and confirm that:

- It exists and is not empty.
- It is in the namespace `BuildFlow.SharedKernel.Domain`.
- It declares the abstract member `GetEqualityComponents()` returning `IEnumerable<object?>`.

**Important:** If the file is missing or incomplete, do not proceed. Restore it from the episode where it was created and verify it against `BuildFlow-V3` first. This episode does not redefine or replace that building block.

Do not modify `BuildFlow-V3`.

---

## Part 1 — Decide How Aggregates Reference Each Other

A user belongs to exactly one tenant, a decision made in Episode 14. The question for this episode is how that relationship is represented in the domain.

There are two schools:

| Approach | What the User holds |
|---|---|
| Reference by identity | A `TenantId` value |
| Reference by object | A navigation property to the full `Tenant` object |

### Decision for BuildFlow

We use **reference by identity**.

The golden rule in Domain-Driven Design is that aggregates reference each other by identity, not by direct object reference. There are three reasons:

1. **Aggregate boundaries.** Each aggregate is an independent consistency unit. Holding the full `Tenant` inside a `User` makes their boundaries overlap and makes it harder to load and save them independently.
2. **No heavy loading.** An object reference can pull an entire aggregate into memory for no reason, and that aggregate can pull another one, in a chain that never ends.
3. **Independence.** Modifying a user must never touch the tenant.

### Scope of this episode

This episode creates only the identifier and the Email value object. It does **not** create the `User` entity and does **not** add a `TenantId` property anywhere. The decision above guides how the `User` aggregate will reference its tenant when that aggregate is built in a later step.

---

## Part 2 — Create the Strongly Typed UserId

### Step 1. Create the Users Directory

Create the following directory if it does not already exist:

```text
src/Modules/Identity/BuildFlow.Identity.Domain/Users/
```

### Step 2. Create UserId.cs

Create:

```text
src/Modules/Identity/BuildFlow.Identity.Domain/Users/UserId.cs
```

Copy and paste:

```csharp
namespace BuildFlow.Identity.Domain.Users;

// Strongly typed identifier for a user.
public readonly record struct UserId(Guid Value)
{
    public static UserId New() => new(Guid.NewGuid());

    public override string ToString() => Value.ToString();
}
```

### Step 3. Understand the Implementation

`UserId` follows exactly the same pattern as `TenantId`:

- `readonly record struct` gives a small, immutable value type with equality based on the value.
- `Value` stores the underlying `Guid`.
- `New()` creates a new identifier.
- `ToString()` returns the underlying `Guid` as a string.

Every strongly typed identifier in the project follows this same pattern. That consistency shows a single decision applied across the project, not scattered individual choices.

A `UserId` and a `TenantId` are both GUIDs underneath, but they are different types, so one cannot be passed where the other is expected.

**Important:** Do not add validation rules, additional factories, or database converters.

---

## Part 3 — Add FluentResults to the Domain Project

### Step 1. Decide: Result or Exception Inside the Domain?

An invalid email entered by a user is an **expected error**, not a programming bug. For this reason, the factory method will return a result instead of throwing an exception.

That raises a dependency question, because the Domain project now needs the Result library. There are two schools:

| Approach | Trade-off |
|---|---|
| The Domain uses `Result` | Consistent with the Result pattern used in every other layer; adds one package dependency to the Domain |
| The Domain throws, and the Application layer converts to `Result` | Keeps the Domain free of any dependency; the conversion lives in the Application layer |

Both approaches are professional. What matters most is being able to justify the choice.

### Decision for BuildFlow

Because the command contract was tied to `Result` earlier in the project, consistency favors the first approach: **`Result` everywhere**.

### Step 2. Add the Package

From the root of `BuildFlow-Tutorial`, run:

```powershell
dotnet add src/Modules/Identity/BuildFlow.Identity.Domain/BuildFlow.Identity.Domain.csproj package FluentResults --version 4.0.0
```

Then build:

```powershell
dotnet build .\BuildFlow-Tutorial.sln
```

### Step 3. Verify the Package

The project file is the source of truth for what is installed, not the Solution Explorer tree. The tree can lag behind after a package is added from the command line.

Open `BuildFlow.Identity.Domain.csproj` and confirm it contains this reference:

```xml
<PackageReference Include="FluentResults" Version="4.0.0" />
```

Version `4.0.0` is the version used by `BuildFlow-V3`, so the tutorial and the final application stay consistent.

If a build of code that uses the package succeeds, the package is installed.

**Important:** Do not add any other package to the Domain project.

---

## Part 4 — Create the Email Value Object

### Step 1. Why a Value Object Instead of a String?

If the email were a plain `string`, three problems would appear:

1. **No validation.** Any arbitrary text can be passed as an email, and an invalid one slips through the system.
2. **Primitive obsession.** A `string` could be a name, an address, or an email. It carries neither the meaning nor the rules of an email.
3. **Repeated validation.** The format check would be repeated everywhere an email is received.

A Value Object solves all three. Validation happens **once, at creation**. After that, wherever an `Email` exists, it is valid by construction. This is called **making invalid states unrepresentable**.

### Step 2. Create Email.cs

Create:

```text
src/Modules/Identity/BuildFlow.Identity.Domain/Users/Email.cs
```

Copy and paste the complete implementation:

```csharp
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
```

Keep the implementation exactly as shown for this episode.

---

## Part 5 — Understand the Implementation

### Inherits from ValueObject

`Email` inherits from the shared `ValueObject` base class, so it gets equality by value for free.

### Private constructor

The constructor is private, so nobody can create an email directly. The only way is the `Create` factory, which validates first. This guarantees that every `Email` that exists is valid.

### The factory returns a Result

`Create` returns `Result<Email>`:

- On an empty or whitespace-only input, it returns a failure with a clear message.
- On a format that does not match, it returns a failure with a clear message.
- On success, it returns the `Email` object.

The possibility of failure is explicit in the method signature.

### Normalization

Before checking the format, the factory normalizes the value:

```csharp
var normalized = email.Trim().ToLowerInvariant();
```

- `Trim()` removes leading and trailing whitespace.
- `ToLowerInvariant()` converts the value to lowercase.

The same email written with different letter casing is logically the same email. Normalization prevents duplication and makes comparison and search easier.

### Equality components

```csharp
protected override IEnumerable<object?> GetEqualityComponents()
{
    yield return Value;
}
```

An email is identified only by its single value. Two `Email` objects with the same value are equal, thanks to the base `ValueObject`.

### The regular expression

The pattern is deliberately simple and readable, and it is compiled once through `RegexOptions.Compiled`:

```text
^[^@\s]+@[^@\s]+\.[^@\s]+$
```

It checks only the general structure: some text, then `@`, then some text, then a dot, then some text, with no whitespace.

**Why not the full RFC-compliant pattern?** The official email standard is very complex. Its pattern is long, hard to read, and can still reject valid addresses. A simple structural check is the wiser choice, and the final verification of an address is a real confirmation email, because the only way to know that an email works is to send a message to it.

**Important:** The confirmation email is **not** implemented in this episode. Do not add any additional validation, such as length limits or domain checks.

---

## Part 6 — Verify the Structure

The relevant Identity Domain structure should now resemble:

```text
BuildFlow.Identity.Domain/
├── BuildFlow.Identity.Domain.csproj
├── Tenants/
│   ├── Enums/
│   │   ├── TenantStatus.cs
│   │   └── TenantPlan.cs
│   ├── Events/
│   │   ├── TenantCreatedEvent.cs
│   │   └── TenantSuspendedEvent.cs
│   ├── TenantId.cs
│   └── Tenant.cs
└── Users/
    ├── UserId.cs
    └── Email.cs
```

Everything related to the User aggregate is grouped under the `Users` directory, in parallel with `Tenants`. This is organization by aggregate.

Do not create the `User` entity, user enums, user events, repositories, or tests in this episode.

---

## Part 7 — Final Verification

Before building the solution, verify the following.

### UserId

- [ ] `Users/UserId.cs` exists in the correct folder.
- [ ] It is a `readonly record struct` with a `Guid Value`.
- [ ] It has `New()` and `ToString()`.
- [ ] It follows exactly the same pattern as `TenantId`.

### Package

- [ ] `BuildFlow.Identity.Domain.csproj` contains a `PackageReference` for `FluentResults` version `4.0.0`.
- [ ] No other package was added.

### Email

- [ ] `Users/Email.cs` exists in the correct folder.
- [ ] `Email` is a sealed class inheriting from `ValueObject`.
- [ ] The constructor is private.
- [ ] `Create` returns `Result<Email>`.
- [ ] `Create` fails on a null, empty, or whitespace-only input.
- [ ] The value is trimmed and converted to lowercase before the format check.
- [ ] The regular expression is simple and compiled once.
- [ ] `GetEqualityComponents()` returns only `Value`.

### Scope

- [ ] No `User` entity was created.
- [ ] No `TenantId` property was added to any user type.
- [ ] `BuildFlow-V3` was not modified.

---

## Part 8 — Build the Tutorial Solution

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

- The `using` directives in `Email.cs`.
- The `ValueObject` base class and the signature of `GetEqualityComponents()`.
- The `FluentResults` package reference in the project file.
- Namespaces and project references.

**Important:** Build `BuildFlow-Tutorial.sln`, not `BuildFlow-V3.sln`.

A successful build confirms compilation. It does not replace the architectural verification checklist.

Do not report a successful build unless the command actually succeeds in the local tutorial checkout.

---

## Part 9 — Commands Used

Run these commands from the root of `BuildFlow-Tutorial`.

### Check the working tree

```powershell
git status --short
```

### Create the Users folder if needed

```powershell
New-Item -ItemType Directory -Force "src\Modules\Identity\BuildFlow.Identity.Domain\Users"
```

### Add FluentResults to the Domain project

```powershell
dotnet add src/Modules/Identity/BuildFlow.Identity.Domain/BuildFlow.Identity.Domain.csproj package FluentResults --version 4.0.0
```

### Build the tutorial solution

```powershell
dotnet build .\BuildFlow-Tutorial.sln
```

The source files `UserId.cs` and `Email.cs` must also be created with the complete code in Part 2 and Part 4.

No new project creation is required for this implementation.

---

## ⚡ Quick Build — For Those in a Hurry

**Prerequisite:** Verify that `src/SharedKernel/Domain/ValueObject.cs` exists and is complete. Stop if it is missing or incomplete.

### Step 1 — Create the Users Folder

```powershell
New-Item -ItemType Directory -Force "src\Modules\Identity\BuildFlow.Identity.Domain\Users"
```

### Step 2 — Create UserId.cs

**Path:** `src/Modules/Identity/BuildFlow.Identity.Domain/Users/UserId.cs`

```csharp
namespace BuildFlow.Identity.Domain.Users;

// Strongly typed identifier for a user.
public readonly record struct UserId(Guid Value)
{
    public static UserId New() => new(Guid.NewGuid());

    public override string ToString() => Value.ToString();
}
```

### Step 3 — Add FluentResults

```powershell
dotnet add src/Modules/Identity/BuildFlow.Identity.Domain/BuildFlow.Identity.Domain.csproj package FluentResults --version 4.0.0
```

### Step 4 — Create Email.cs

**Path:** `src/Modules/Identity/BuildFlow.Identity.Domain/Users/Email.cs`

```csharp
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
```

### Step 5 — Verify the Design

- Aggregates reference each other by identity, not by object.
- `UserId` follows the same pattern as `TenantId`.
- `Email` can only be created through `Create`, so every `Email` is valid.
- Expected errors return a `Result` instead of throwing.
- The email is normalized before validation.
- The pattern is simple, and real confirmation happens by sending an email.

### Step 6 — Build

```powershell
dotnet build .\BuildFlow-Tutorial.sln
```

Expected result:

```text
Build succeeded.
```

---

## Part 10 — Commit Information

The documentation and implementation must be committed separately when appropriate.

**Start Commit:** [`feat: complete Episode 16 implementation`](https://github.com/luaay/BuildFlow-Tutorial/commit/19c756ea41a05b6d9c69e6b10ef394819e705481) — the code of Episode 16 is the starting point of this episode.

**End Commit:** the implementation commit created after this episode is complete and the solution builds. Its message is:

```text
feat: add UserId and Email value object
```

The code at this commit is the final code of Episode 17.

**Suggested documentation commit message:**

```text
docs: add Episode 17 practical implementation guide
```

Do not claim that a commit exists in your local repository until you have created it.

### Documentation-only Git commands

If you are committing only this documentation file:

```powershell
git add docs/code/episode-17.md
git commit -m "docs: add Episode 17 practical implementation guide"
git push
```

Do not stage unrelated application changes.

---

## Episode Summary

In this episode, we started the building blocks of the User aggregate:

1. Applied the decision that aggregates reference each other by identity, not by object.
2. Created the strongly typed `UserId` with the same pattern as `TenantId`.
3. Added `FluentResults` to the Identity Domain project, keeping the Result pattern consistent across layers.
4. Created `Email`, the first real Value Object in the project, with a private constructor and a validating factory.
5. Normalized the email before validation, so equal addresses have one representation.
6. Used a simple, readable, compiled regular expression instead of the full email standard.

The episode does not create the `User` entity, a tenant reference inside it, a confirmation-email flow, or any additional validation. Those additions belong to the subsequent episodes.

The central engineering principle is:

> **Reference other aggregates by identity, and model values that carry rules as Value Objects, so validation happens once and invalid states cannot be represented.**

**Implementation Target:** `BuildFlow-Tutorial`  
**Final Comparison:** `BuildFlow-V3` — Read-Only. Never modify it.
