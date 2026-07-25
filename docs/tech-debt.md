# Tech Debt

- **No connection pooling** — each `TursoConnection.Open()` creates a fresh `HttpClient`/stream. Fine for initial testing; will not scale under load.
- **No retry/backoff** for transient network errors.
- **Unverified against a live Turso database** — written directly against the published Hrana spec with no outbound network access to `*.turso.io` during development. Field names, error shapes, and edge cases (nulls, blobs, large integers) need real verification.
- **No EF Core integration** — no `UseTurso()`, `DbContextOptionsBuilder` extension, type mapping, or migrations SQL generator. Milestone 2+.
- **Positional parameters only** — `TursoParameterCollection.ToPositionalValues()` ignores `ParameterName`, even though the Hrana wire format supports `named_args`.
