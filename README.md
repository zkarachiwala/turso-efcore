# Turso.Data — a raw ADO.NET provider for Turso (libSQL)

**Status: Milestone 1 (connection layer) — written, not yet built or run against a live database.**

This project implements .NET database connectivity to Turso directly against
the [Hrana v2 HTTP pipeline protocol](https://docs.turso.tech/sdk/http/reference),
with **no dependency on any third-party libSQL client library** — by design,
per the finding that no official Turso/libSQL client exists for .NET, and the
community options (`libsql-client-dotnet`, `Nelknet.LibSQL`,
`bunny-libsql-client`) are all small, single-maintainer, or explicitly WIP.

## Project layout

```
src/Turso.Data/
├── Turso.Data.csproj
├── TursoConnection.cs         # DbConnection
├── TursoCommand.cs            # DbCommand
├── TursoDataReader.cs         # DbDataReader (materialized, not streamed)
├── TursoTransaction.cs        # BEGIN/COMMIT/ROLLBACK over the same stream
├── TursoParameter.cs          # DbParameter + DbParameterCollection
├── TursoConnectionStringBuilder.cs
├── TursoException.cs
└── Hrana/
    ├── HranaModels.cs         # JSON wire types for /v2/pipeline
    └── HranaPipelineClient.cs # HTTP client: auth, baton/session tracking

samples/Turso.Data.Demo/       # Manual smoke test: SELECT 1 against a real DB
```

## What's implemented (Milestone 1 scope)

- Open a connection from a connection string (`Data Source=...;Auth Token=...`
  or a bare `libsql://...?authToken=...` URL)
- Execute a SQL statement with positional parameters via `/v2/pipeline`
- Read back rows through a standard `DbDataReader`
- Basic transactions via `BEGIN` / `COMMIT` / `ROLLBACK` statements on the
  same baton-tracked stream

## What's explicitly NOT done yet

- **Not wired into EF Core at all.** No `UseTurso()`, no `DbContextOptionsBuilder`
  extension, no type mapping, no migrations SQL generator. That's Milestone 2+.
- **Not tested against a live Turso database.** This was written directly
  against the published Hrana spec in an environment with no outbound network
  access to `*.turso.io`. Field names, error shapes, and edge cases (nulls,
  blobs, large integers) need real verification before trusting this.
- No connection pooling — each `TursoConnection.Open()` creates a fresh
  `HttpClient` and stream. Fine for initial testing; will bite you under load
  (this is exactly the failure mode the `BMDRM.LibSql.Core` team hit).
- No retry/backoff for transient network errors.
- No WebSocket transport (HTTP pipeline only) — fine for a server-side app,
  would need revisiting for scenarios wanting lower per-request overhead.

## How to actually validate this

You'll need the .NET 8 SDK and a real Turso database (the free tier is enough):

```bash
cd samples/Turso.Data.Demo
TURSO_URL="libsql://your-db-your-org.turso.io" \
TURSO_TOKEN="your-token-from-turso-cli" \
dotnet run
```

Expect friction on the first run — this is the point where the "docs vs.
reality" gaps in the Hrana response shape will surface. Start there before
touching the EF Core integration layer.
