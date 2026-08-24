# GenAI Tooling — Task Management REST API

## 1. Overview

This project was created as part of a Generative AI coding exercise.

The objective was to use a GenAI coding tool to generate a RESTful API for a
simple task management system and then review and validate the generated
implementation.

The API supports:

- Create, read, update and delete tasks
- Task title, description, status and due date
- Association between tasks and users
- Authentication and authorization
- Pagination and filtering
- Input validation
- Centralized error handling
- Automated tests

## 2. GenAI Tool Used

**Claude Code**

Claude Code was used to generate the initial project structure and
implementation based on the requirements provided in the prompt.

The generated code was treated as a starting point and was reviewed and executed
before considering the implementation complete.

## 3. Prompt Used

The following prompt was provided to Claude Code:

``` text
Generate a complete REST API scaffold for a simple Task Management System using:
	- C#
	- ASP.NET Core Web API
	- .NET 8
	- EF Core
	- SQL Server
	- Swagger
	- DI
	- DTOs
	- FluentValidation 
	- JWT Bearer authentication.

FUNCTIONAL REQUIREMENTS

CRUD for tasks. 
Each Task has Id, Title, Description, Status, DueDate, UserId.
Assume a basic User model exists.

ENDPOINTS

POST /api/tasks, GET /api/tasks, GET /api/tasks/{id},
PUT /api/tasks/{id}, DELETE /api/tasks/{id}

Authenticated user must only access and modify their own tasks.
the following endpoint must support pagination, filtering by status, ordering by due date
GET /api/tasks

AUTHENTICATION

Use the authenticated user's ID from the JWT claims rather than accepting UserId
from the request body as the source of truth. 
Users must not read, update or delete another user's tasks. 

Return appropriate status codes: 200, 201, 204, 400, 401, 403 when appropriate, 404.

VALIDATION

	- Title required with a reasonable max length
	- description max length
	- Status must contain only valid values (use an enum: Pending, InProgress, Completed,
Cancelled)
	- DueDate must be valid
	UserId must not be trusted from the client.

ARCHITECTURE

	- Controllers
    - application/service layer
	- domain entities
	- infrastructure
	- DTOs
	- Repository pattern

ERROR HANDLING

Centralized handling via middleware or ProblemDetails, with consistent responses.

DATABASE

	- EF Core entity configuration 
	- DbContext: Task entity, User relationship, primary keys, foreign key, appropriate indexes, required fields. 
	- migrations.

EDGE CASES

	- Updating/deleting a task that does not exist
	- accessing another user's task
	- invalid status
    - empty title; excessively long title/description
	- invalid pagination parameters; very large page sizes; due dates in the past; concurrent
updates if applicable.

Do not invent business rules!

TESTING

	tests with 
		- xUnit

OUTPUT

	- Architecture Overview
	- Project Structure
	- Generated Code
	- API Endpoints
	- Authentication 
	- Authorization
	- Validation
	- Error Handling
	- Database
	- EF Core Configuration
	- Tests
	- Edge Cases
	- Assumptions
	

```

- **Names the failure mode, not just the rule.** *"ID from the JWT claims rather
  than from the request body"* — the most common security bug in generated CRUD
  APIs, stated as a prohibition.
- **Forbids explicitly.** Without *"no unnecessary abstractions"*, the model
  defaults to a generic repository and a mediator.
- **Constrains the output format.** Named sections force assumptions and edge
  cases into the open, instead of buried in code.

## 4. Representative Generated Code

The domain entity, where the invariants concentrate:

builder.Property(t => t.Status).HasConversion<int>().IsRequired();

builder.HasOne<User>()
       .WithMany()
       .HasForeignKey(t => t.UserId)
       .OnDelete(DeleteBehavior.Cascade);

// Composite index matching the real query shape: every listing filters by user
// first, then optionally by status, then orders by due date.
builder.HasIndex(t => new { t.UserId, t.Status, t.DueDateUtc });
```

**Migration required:**

``` bash
dotnet ef migrations add InitialCreate --project src/TaskManager.Infrastructure --startup-project src/TaskManager.Api
```

It creates `Tasks` with a `uniqueidentifier` primary key, the foreign key to
`Users` with cascade delete, the composite index, and `RowVersion` as
`rowversion`.

## 11. Validation of the AI-Generated Code

After receiving the generated implementation I built the project, ran the
automated tests and started the API.

The build succeeded with **zero warnings**. The first test run failed **10 of 18
tests**, exposing two defects that were invisible from reading the code.

### Issue 1 — `rowversion` is SQL Server-only

``` text
SQLite Error 19: NOT NULL constraint failed: Tasks.RowVersion
```

The generated configuration mapped the concurrency token unconditionally:

``` csharp
builder.Property(t => t.RowVersion).IsRowVersion();
```

`rowversion` is a SQL Server concept — the server generates the value on every
update. Against any other provider the column is created `NOT NULL` with nothing
to populate it, so **every insert fails**.

The fix maps it conditionally:

``` csharp
if (Database.IsSqlServer())
    modelBuilder.Entity<TaskItem>().Property(t => t.RowVersion).IsRowVersion();
else
    modelBuilder.Entity<TaskItem>().Ignore(t => t.RowVersion);
```

This defect compiled without a single warning and would have passed code review.
It only appears at runtime, against a provider other than SQL Server.

### Issue 2 — Foreign key constraint in tests

``` text
SQLite Error 19: FOREIGN KEY constraint failed
```

The generated tests created `TaskItem` instances using random `Guid` values as
`UserId` without creating the corresponding `User` first.

Against a mocked `DbContext` this would have passed forever. It was the **real
database** that rejected it — which is the argument for not mocking persistence
in tests that verify persistence.

The tests now create a valid user first:

``` csharp
private static async Task<Guid> NewUserAsync(AppDbContext db)
{
    var user = new User($"{Guid.NewGuid():N}@demo.dev", "Test User");
    db.Users.Add(user);
    await db.SaveChangesAsync();
    return user.Id;
}
```

For tests involving ownership, two separate users are created — one owner, one
requester.

After both corrections the suite passes **18 of 18**, and the API starts and
serves requests through Swagger.

### How the API itself was verified

- **Authentication:** calling `GET /api/tasks` with no token, an expired token
  and a token signed with a different key — all return `401`.
- **Authorization between users:** create a task as user A, capture the id, sign
  in as user B and call `GET`, `PUT` and `DELETE` on that id. All three must
  return `404`. This is the check that catches the most serious generated bug.
- **Validation failures:** empty title, a 5,000-character title, a status of
  `"Banana"`, `pageSize=100000`, `page=-1`. Each returns `400` or is normalized —
  never `500`.
- **Persistence:** restart the API and re-read; then inspect the table directly
  to confirm `Status` is stored as `int` and `DueDateUtc` as UTC.

## 12. Edge Cases Considered

| Case | Behaviour |
|---|---|
| Update a task that does not exist | `404` |
| Delete a task that does not exist | `404` |
| Access another user's task | `404`, not `403` |
| Invalid status | `400` at model binding |
| Empty title | `400`; the entity throws as a backstop |
| Title or description too long | `400`, limits shared as constants |
| `page <= 0` | normalized to 1 |
| `pageSize` too large | capped at 100 |
| Due date in the past | accepted — see Assumptions |
| Due date without a `DateTimeKind` | rejected |
| Concurrent updates | `rowversion` → `409` |
| Missing or invalid authentication | `401` |

## 13. Assumptions and Deviations from the Prompt

Reading the output against the prompt surfaced four deliberate deviations. Two of
them came from tensions inside the prompt itself — identifying those was part of
reviewing the output, not just reading the code.

| Prompt asked | Generated | Why |
|---|---|---|
| `Task` entity | `TaskItem` | `Task` collides with `System.Threading.Tasks.Task`; every async member would need full qualification |
| `403 Forbidden when appropriate` | `404` for another user's task | a 403 confirms the id exists, enabling enumeration |
| edge case "due dates in the past" | accepted, documented | the prompt also says not to invent rules; backdating a task is legitimate |
| "concurrent updates if applicable" | `rowversion` added | judged applicable: two simultaneous PUTs otherwise silently produce last-write-wins |

Further assumptions:

- No repository layer, per the instruction to avoid unnecessary abstraction.
- No registration flow — the prompt states a User model already exists. A
  development-only endpoint issues tokens for seeded users so that authorization
  can be exercised between two identities.
- `Status` is set to `Pending` on creation and only changes through update.

## 14. Improvements Made After Reviewing the Generated Code

**`rowversion` mapped conditionally by provider.** See Issue 1. The generated
code was correct for SQL Server and broken for everything else.

**Tests respect the foreign key.** See Issue 2. The generated tests would have
passed forever against a mock.

**Tests were executed, not just read.** The generated tests were not considered
sufficient simply because they existed. Running them against a real database
exposed a constraint violation that reading the test code could not.

**Assertions were checked for the ability to fail.** Green is not enough:
inverting an assertion must make it fail. A test that passes either way asserts
nothing — a failure mode this class of tool produces regularly, and the most
dangerous output it can generate, because every automated signal says the code
is fine.

## 15. What Was Not Delegated

Some decisions were made before prompting, because they define what "correct"
means and the model has no way to infer them:

- returning `404` instead of `403` for resources owned by somebody else
- validating in two layers, so the entity remains correct without the validator
- indexing by the real query shape rather than by the foreign key alone
- rejecting a `DateTime` with no `Kind` instead of silently assuming UTC

The model was fast at producing the code once those were fixed. It had no opinion
worth trusting about which of them was right.

## 16. Conclusion

Claude Code significantly accelerated the initial implementation by generating
the project structure, application code and tests from the requirements in the
prompt.

The generated code was not accepted without validation. The project was built and
executed, and the automated tests exposed two defects that required manual
correction — neither of which was visible from reading the code, and neither of
which produced a compiler warning.

The exercise demonstrated that GenAI is useful for accelerating development, and
that a green build is not evidence of correctness. The output still requires
developer review, execution against real infrastructure, and judgement about the
decisions the model is not equipped to make.