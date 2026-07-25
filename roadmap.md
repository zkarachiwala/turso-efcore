# Turso.Data — Roadmap

An ADO.NET provider and EF Core integration for Turso (libSQL), built directly
against the Hrana v2 HTTP pipeline protocol with no dependency on any
third-party libSQL client library. **Goal: ship as a reusable NuGet package**
(`Turso.Data`), consumable by any .NET project — not tied to a specific
consuming app.

## Milestone 0 — Project setup & scaffolding ✅ done

- Repo layout: `src/Turso.Data/` (with `Parameters/`, `Hrana/` subfolders),
  `samples/Turso.Data.Demo/`
- Shared build config: root `Directory.Build.props` (target framework,
  nullable, langversion), root `.gitignore`
- Target framework decision: `net10.0` minimum
- Test framework: xUnit test project scaffolded (`tests/Turso.Data.Tests/`),
  wired into the build — so every milestone from here on adds its own tests
  as it goes, rather than deferring all testing to one later milestone
- Documentation scaffolding: `CLAUDE.md`, `docs/architecture-decisions.md`,
  `docs/tech-debt.md`, `roadmap.md`
- **Done when:** repo builds cleanly with no ad-hoc per-project config
  duplication, an (even empty) test project builds and runs, and
  contributor-facing docs exist before feature work starts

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

## Milestone 5 — CI pipeline & full test coverage ⬜ not started

- Builds on the xUnit project scaffolded in Milestone 0 and the unit/
  integration tests added alongside Milestones 1–4
- Fills remaining coverage gaps: integration tests against a real Turso
  database, unit tests for type mapping and SQL generation
- CI pipeline running the full suite on every PR

## Milestone 6 — NuGet packaging & publishing ⬜ not started

- Finalize package metadata (`PackageId`, version, license, repo URL, release
  notes) in `Turso.Data.csproj`
- `dotnet pack` produces a valid `.nupkg`
- **Done when:** `Turso.Data` is published to nuget.org (or ready to publish,
  pending a go/no-go decision)
