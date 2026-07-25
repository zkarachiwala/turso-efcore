# Turso.Data — Roadmap

An ADO.NET provider and EF Core integration for Turso (libSQL), built directly
against the Hrana v2 HTTP pipeline protocol with no dependency on any
third-party libSQL client library. **Goal: ship as a reusable NuGet package**
(`Turso.Data`), consumable by any .NET project — not tied to a specific
consuming app.

## Milestone 1 — Bare connection layer ✅ scaffolded, compiles

- `TursoConnection`, `TursoCommand`, `TursoDataReader`, `TursoTransaction`
  implemented over Hrana HTTP (`/v2/pipeline`)
- No third-party libSQL client dependency
- **Status:** compiles cleanly against `net10.0`; not yet run against a live
  database
- **Done when:** `samples/Turso.Data.Demo` runs locally and `SELECT 1`
  round-trips successfully against a real Turso database

## Milestone 2 — Wire it into EF Core ⬜ not started

- `TursoOptionsExtension` + `UseTurso()` on `DbContextOptionsBuilder`
- Register provider services, borrowing type mapping / SQL generation from
  `Microsoft.EntityFrameworkCore.Sqlite` rather than reinventing LINQ
  translation
- **Done when:** a trivial one-entity `DbContext` can `Add()` +
  `SaveChanges()` + `ToListAsync()` against Turso

## Milestone 3 — Migrations ⬜ not started

- `TursoMigrationsSqlGenerator` (likely a thin subclass of SQLite's)
- **Done when:** `dotnet ef migrations add` / `database update` correctly
  creates tables on a real Turso database

## Milestone 4 — Harden the connection layer ⬜ not started

- Connection pooling (currently opens a fresh `HttpClient` per connection —
  the exact problem that broke `BMDRM.LibSql.Core` under load)
- Retry/backoff for transient network errors
- Named parameter support (currently positional-only — see `docs/tech-debt.md`)
- Transaction semantics validated against Hrana's actual batch behavior, not
  just `BEGIN`/`COMMIT` statements sent individually

## Milestone 5 — Test suite & CI ⬜ not started

- Integration tests against a real Turso database (xUnit)
- Unit tests for type mapping and SQL generation
- CI pipeline running the suite on every PR

## Milestone 6 — NuGet packaging & publishing ⬜ not started

- Finalize package metadata (`PackageId`, version, license, repo URL, release
  notes) in `Turso.Data.csproj`
- `dotnet pack` produces a valid `.nupkg`
- **Done when:** `Turso.Data` is published to nuget.org (or ready to publish,
  pending a go/no-go decision)
