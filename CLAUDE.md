# CLAUDE.md - Turso.Data

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Overview
Raw ADO.NET provider for Turso (libSQL) built directly against the Hrana v2 HTTP pipeline protocol. Milestone 1 (connection layer) only — no EF Core integration yet, unverified against a live Turso database.

## Tech Stack
- .NET 10 (`net10.0`), C# `LangVersion=latest`
- `System.Text.Json` (in-box, no package reference)
- xUnit (`tests/Turso.Data.Tests/`)

## Project Structure
- `src/Turso.Data/` - public ADO.NET surface (`TursoConnection`, `TursoCommand`, `TursoDataReader`, `TursoTransaction`, `TursoConnectionStringBuilder`, `TursoException`), one type per file
- `src/Turso.Data/Parameters/` - `TursoParameter`, `TursoParameterCollection`
- `src/Turso.Data/Hrana/` - internal Hrana v2 wire protocol: `HranaPipelineClient` (transport) + request/response DTOs
- `samples/Turso.Data.Demo/` - manual smoke test against a real Turso database
- `tests/Turso.Data.Tests/` - xUnit test project (empty scaffold — no tests written yet)
- `Turso.Data.slnx` - solution file (XML format, replaces classic `.sln`), references all 3 projects
- `global.json` - pins the .NET SDK version
- `Directory.Packages.props` - central NuGet package version management; add new packages here, not with an inline `Version=` in a `.csproj`
- `.editorconfig` - style/formatting rules enforced by `dotnet format` (checked in CI), not documented here
- `.gitattributes` - line-ending normalization (`eol=lf`)
- `.github/workflows/build.yml` - CI: format check + build + test on push/PR
- `LICENSE` - MIT
- `docs/architecture-decisions.md` - ADR log (the "why" behind design choices)
- `docs/tech-debt.md` - known debt log
- `roadmap.md` - milestone plan (goal: ship as a reusable NuGet package)

## Commands
- Build: `dotnet build Turso.Data.slnx`
- Test: `dotnet test Turso.Data.slnx`
- Format check: `dotnet format Turso.Data.slnx --verify-no-changes` (must pass — CI enforces this)
- Smoke test: `cd samples/Turso.Data.Demo && TURSO_URL="libsql://..." TURSO_TOKEN="..." dotnet run`

## Architecture Rules
- `TursoConnection` owns one `HranaPipelineClient` per open connection; `Open()` only parses the connection string — no round trip until a command runs
- All Hrana communication goes through `HranaPipelineClient` (baton/session tracking, sticky `base_url` redirects) — don't bypass it
- Transactions are `BEGIN`/`COMMIT`/`ROLLBACK` sent as plain SQL over the same baton-tracked stream
- `TursoDataReader` is `public` (not `internal`) to match `SqliteDataReader`/`NpgsqlDataReader` convention, so callers can cast to it for provider-specific members
- Decision rationale → `docs/architecture-decisions.md` (update when making a new architectural decision)
- Known limitations/debt → `docs/tech-debt.md` (update when deliberately deferring something)
- Milestone plan → `roadmap.md` (update when scope/sequencing changes)

## Code Conventions

### Patterns We Use
- One type per file
- `record` + `init` for wire DTOs (immutable after construction)
- `sealed` classes for the public ADO.NET surface
- Async methods hold the real logic; sync methods wrap with `.GetAwaiter().GetResult()`
- File-scoped namespaces
- `[AllowNull]` on override setters whose base member's nullability annotation requires it (e.g. `ConnectionString`, `CommandText`, `ParameterName`) — coalesce `null` to `string.Empty` in the setter, don't just suppress the warning
- `TreatWarningsAsErrors` is on — a build with any warning fails; fix it, don't suppress it

### Patterns We DON'T Use (Never Suggest)
- WebSocket transport (HTTP pipeline only — permanent, see `docs/architecture-decisions.md`)

### Not Yet Implemented (planned, see `roadmap.md` Milestone 4)
- Connection pooling (fresh `HttpClient` per `Open()`)
- Retry/backoff for transient errors
- Named parameter binding (positional only — `ParameterName` is currently ignored)

## Testing
- xUnit project exists (`tests/Turso.Data.Tests/`) but has no tests written yet
- Validate against a live Turso database before trusting new tests here — Milestone 1 was written from the protocol spec alone with unverified edge cases (nulls, blobs, large integers, error shapes)

## Domain Terms
- Baton - server-side session/stream continuation token returned by each `/v2/pipeline` response
- Pipeline - the `/v2/pipeline` HTTP endpoint (Hrana v2 transport)
- Stmt / Stream - Hrana's statement and stream request/response concepts
