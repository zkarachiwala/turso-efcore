# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## What this is

Raw ADO.NET provider for Turso (libSQL), built directly against the Hrana v2
HTTP pipeline protocol — no third-party libSQL client dependency.

Status: Milestone 1 (connection layer) only, unverified against a live Turso
DB. No EF Core integration yet.

## Commands

No `.sln`, no test project yet.

```bash
dotnet build src/Turso.Data/Turso.Data.csproj

# Manual smoke test against a real Turso DB (needs network + a real database)
cd samples/Turso.Data.Demo
TURSO_URL="libsql://your-db-your-org.turso.io" TURSO_TOKEN="..." dotnet run
```

Both projects target `net10.0` (minimum supported).

## Architecture

`src/Turso.Data/` implements standard `System.Data.Common` classes. Public
ADO.NET surface types live at the project root, one type per file; the
`Parameters/` and `Hrana/` subfolders hold grouped/internal concerns:

- `TursoConnection` — owns a `HranaPipelineClient` per open connection; `Open()` only parses the connection string, no round trip until a command runs.
- `TursoCommand` — one Hrana `execute` request per `CommandText`+params. `Cancel()` is a no-op (no server-side cancellation; use the `CancellationToken` on async execute methods instead).
- `TursoDataReader` — wraps a fully materialized `StmtResult` (not streamed).
- `TursoTransaction` — `BEGIN`/`COMMIT`/`ROLLBACK` as plain SQL over the same stream; `BeginDbTransaction` accepts and discards the caller's requested `IsolationLevel` (SQLite has none beyond default deferred). Disposing without commit/rollback auto-rolls-back.
- `TursoConnectionStringBuilder.Parse(...)` — accepts `Data Source=...;Auth Token=...` or a bare `libsql://...?authToken=...` URL.
- `Parameters/TursoParameterCollection` — **positional only**: `ToPositionalValues()` sends values in add-order and ignores `ParameterName` entirely, even though the Hrana wire format supports `named_args`. Don't assume name-based binding works.
- `Hrana/HranaPipelineClient` (internal) — the transport. Owns `HttpClient`, Bearer auth, and the **baton** (session token threaded from each `/v2/pipeline` response into the next request). Applies server-issued `base_url` redirects for sticky sessions.
- `Hrana/HranaRequestModels.cs` / `HranaResponseModels.cs` / `HranaValue.cs` — JSON wire types for `/v2/pipeline`, split by request/response side, implemented as `record` types with `init` properties (immutable after deserialization/construction). `HranaValue` is the one type with real logic (`From`/`ToClrValue` CLR conversion).

`TursoDataReader` is `public` (not `internal`) to match the convention of other ADO.NET providers (`SqliteDataReader`, `NpgsqlDataReader`), so callers can access provider-specific members via a cast; its constructor stays `internal` since it takes an internal `StmtResult`.

Deliberate current limitations — don't "fix" incidentally, they're scoped milestones:
- No connection pooling (fresh `HttpClient` per `Open()`)
- No retry/backoff
- HTTP pipeline only, no WebSocket transport

Pattern to follow: async methods hold the real logic; sync methods wrap them with `.GetAwaiter().GetResult()`.
