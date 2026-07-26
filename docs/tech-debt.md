# Tech Debt

Register of known limitations and deferred work. `Milestone` is where it's
scheduled to be resolved; `Unscheduled` means it has no home yet and needs
one — treat that as a gap to close, not a stable state.

| Item | Description | Fix | Milestone |
|---|---|---|---|
| No connection pooling | Each `TursoConnection.Open()` creates a fresh `HttpClient`/stream via `new HttpClient()` — the well-documented .NET anti-pattern of one `HttpClient` per connection instead of a shared one, which exhausts sockets under load. | Switch `HranaPipelineClient` to accept an `HttpClient`/`IHttpClientFactory` rather than constructing its own. | Milestone 4 |
| No retry/backoff | No handling for transient network errors on Hrana requests. | Add a retry/backoff policy around `HranaPipelineClient` requests. | Milestone 4 |
| Unverified against a live Turso database | Written directly against the published Hrana spec with no outbound network access to `*.turso.io` during development. Field names, error shapes, and edge cases (nulls, blobs, large integers) need real verification. | Run `samples/Turso.Data.Demo` against a real Turso database; verify each edge case. | Milestone 1 ([#2](https://github.com/zkarachiwala/turso-efcore/issues/2)) |
| `TursoDataReader` never consults `HranaColumn.DeclType` | `GetValue`/`GetFieldType`/`GetDateTime` only look at the wire-level storage class (`HranaValue.Type`), never the column's declared type — see ADR-3. Without it, there's no way to distinguish an intentional REAL/INTEGER-encoded date from an ordinary number. | Gate datetime interpretation on `DeclType`, per ADR-3. | Milestone 1 ([#7](https://github.com/zkarachiwala/turso-efcore/issues/7)) |
| No EF Core integration | No `UseTurso()`, `DbContextOptionsBuilder` extension, type mapping, or migrations SQL generator. | Build the EF Core provider. | Milestone 2 |
| Positional parameters only | `TursoParameterCollection.ToPositionalValues()` ignores `ParameterName`, even though the Hrana wire format supports `named_args`. | Support `named_args` and named parameter binding. | Milestone 4 |
