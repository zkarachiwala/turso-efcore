# Tech Debt

- **No connection pooling** — each `TursoConnection.Open()` creates a fresh `HttpClient`/stream via `new HttpClient()`. Fine for initial testing; will not scale under load — this is the well-documented .NET anti-pattern of creating an `HttpClient` per request/connection instead of sharing one via `IHttpClientFactory`, which exhausts sockets under load. Fix: switch `HranaPipelineClient` to accept an `HttpClient`/`IHttpClientFactory` rather than constructing its own.
- **No retry/backoff** for transient network errors.
- **Unverified against a live Turso database** — written directly against the published Hrana spec with no outbound network access to `*.turso.io` during development. Field names, error shapes, and edge cases (nulls, blobs, large integers) need real verification.
- **`TursoDataReader` never consults `HranaColumn.DeclType`** — `GetValue`/`GetFieldType`/`GetDateTime` only look at the wire-level storage class (`HranaValue.Type`: integer/float/text/blob/null), never the column's declared type. This matters specifically for datetimes (see ADR-3): without consulting `DeclType`, there's no way to distinguish an intentional REAL/INTEGER-encoded date from an ordinary number.
- **No EF Core integration** — no `UseTurso()`, `DbContextOptionsBuilder` extension, type mapping, or migrations SQL generator. Milestone 2+.
- **Positional parameters only** — `TursoParameterCollection.ToPositionalValues()` ignores `ParameterName`, even though the Hrana wire format supports `named_args`.
