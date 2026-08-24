# MusicPlayer

Library and playlist management for a music streaming service, built with
**.NET 9**, **Clean Architecture**, **TDD**, and an **Angular** front-end.

The full user story and business rules live in [`docs/user-story.md`](docs/user-story.md).

---

## Running the project

### Prerequisites

| Tool | Version |
|---|---|
| .NET SDK | 9.0 |
| Docker | with Compose v2 |
| Node.js | 20+ (front-end only) |

### 1. Start the database

```bash
docker compose up -d
```

Starts SQL Server 2022 on port `1433`. The compose `healthcheck` guarantees the
engine is accepting connections before the API tries to migrate — without it,
the migration runs against a container that already answers on the port but is
still initializing.

### 2. Start the API

```bash
dotnet run --project src/MMP.Api --urls http://localhost:5080
```

On startup the API applies migrations and seeds the database. Swagger at
**http://localhost:5080/swagger**.

### 3. Start the front-end

```bash
npm --prefix frontend/musicplayer-web start
```

Available at **http://localhost:4200**.

### Demo credentials

```
e-mail:   demo@musicplayer.dev
password: Demo@12345
```

The account ships with a populated playlist, and the catalog holds 32 tracks
spread across 8 genres and 7 decades — the variety the recommendation engine
needs in order to have anything to score during a demo.

### Running the tests

```bash
dotnet test
```

The tests **do not require Docker**: domain and application never touch
infrastructure, and the repository and integration tests use in-memory SQLite.

---

## Architecture

```
src/
├── MMP.Domain/          entities, invariants, recommendation service
├── MMP.Application/     use cases and ports (interfaces)
├── MMP.Infrastructure/  EF Core, SQL Server, JWT, hashing
└── MMP.Api/             controllers, DI, error handling

tests/
├── MMP.Domain.Tests/          invariants and the recommendation engine
├── MMP.Application.Tests/     use cases, repositories substituted
├── MMP.Infrastructure.Tests/  repositories against SQLite
├── MMP.Api.Tests/             controllers with substituted handlers
└── MMP.Api.IntegrationTests/  the real API over SQLite
```

### The dependency rule

```
Domain  <-  Application  <-  Infrastructure
                ^                 ^
                |                 |
                +------ Api ------+
```

`Domain` references nothing. `Application` declares **ports**
(`IPlaylistRepository`, `IUnitOfWork`, `IPasswordHasher`, `ITokenGenerator`) and
`Infrastructure` implements them. `Api` exists only as the *composition root*:
it is the single project that knows both ends.

The effect is verifiable: the domain tests never instantiate a `DbContext`,
never spin up a `WebApplicationFactory`, and use no mocks at all.

### Design decisions

**The aggregate root is Playlist, not Track.** CRUD over `Track` would carry
anemic business rules. `Playlist` concentrates real invariants — contiguous
positions, no duplicates, capacity limit, ownership — which is what gives the
domain and the TDD cycle something to work with.

**Encapsulated collection.** `_items` is a private field exposed as
`IReadOnlyList`. There is no `playlist.Items.Add(...)`: every mutation goes
through an entity method that enforces the invariants. EF maps the private field
as a *field-only navigation*, so persistence works without the entity having to
expose a mutable collection just to please the ORM.

**`Items` re-sorts on every access.** EF Core does not guarantee the load order
of a collection. Trusting insertion order would work in unit tests and break in
production — ordering is an entity invariant, not the database's responsibility.

**Unit of Work separate from the repositories.** No repository calls
`SaveChanges`. The use case decides when to commit, because it is the one that
knows the transactional boundary of the operation.

**Specific repositories, not a generic `IRepository<T>`.** A generic abstraction
that returns `IQueryable` abstracts nothing — it leaks ORM semantics into the
layers above.

**Use cases registered one by one.** No mediator and no reflection scanning: the
list of system operations is explicit in `Application/DependencyInjection.cs`,
and the compiler flags any orphaned handler.

**`ICommandHandler` / `IQueryHandler` instead of one interface per handler.**
An `IFoo`/`Foo` pair with a single implementation forever abstracts nothing — it
only duplicates declarations and signals a substitution that will never happen.
Generic contracts, by contrast, abstract a **family** of types:

```csharp
public sealed class CreateP