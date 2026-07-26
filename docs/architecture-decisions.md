# Architecture Decisions

| # | Title | Status |
|---|---|---|
| 1 | No third-party libSQL client dependency | Accepted |
| 2 | HTTP pipeline transport only, no WebSocket | Accepted |
| 3 | Datetime handling is declared-type-driven, TEXT ISO-8601 only for now | Accepted |

## ADR-1: No third-party libSQL client dependency
**Decision:** Build directly against the published Hrana v2 HTTP pipeline spec instead of using a community libSQL client.
**Context:** No official Turso/libSQL client exists for .NET. Community options (`libsql-client-dotnet`, `Nelknet.LibSQL`, `bunny-libsql-client`) are small, single-maintainer, or explicitly WIP.
**Consequences:** Full control over the wire protocol, but we own all HTTP/JSON serialization a client library would normally provide, and we're unverified against a live server ([Milestone 1 tracking issue #2](https://github.com/zkarachiwala/turso-efcore/issues/2)).

## ADR-2: HTTP pipeline transport only, no WebSocket
**Decision:** Use Hrana's HTTP pipeline transport exclusively.
**Context:** Simpler to implement than a WebSocket-based stream; sufficient for a server-side ADO.NET provider.
**Consequences:** Slightly higher per-request overhead than WebSocket transport. Acceptable for now; revisit if a low-latency scenario needs it.

## ADR-3: Datetime handling is declared-type-driven, TEXT ISO-8601 only for now
**Decision:** `TursoDataReader` interprets a column as a datetime only when its
declared type (`HranaColumn.DeclType`, from `sqlite3_column_decltype`-equivalent
metadata Hrana returns) is `date`/`datetime`/`timestamp`, and only supports the
TEXT ISO-8601 storage convention. REAL (Julian day) and INTEGER (Unix time)
encodings are explicitly unsupported until a concrete need arises.
**Context:** SQLite has no native datetime storage class — by design, it's the
application's job to pick and enforce a convention (TEXT, REAL, or INTEGER),
not the database's. Auto-detecting the convention from the runtime value alone
is exactly the approach mature ecosystems have moved away from: Python's
`sqlite3` module deliberately deprecated/removed its own built-in datetime
auto-adapters in 3.12 because they were ambiguous and buggy in ways that
couldn't be fixed without breaking behavior; Go's `mattn/go-sqlite3` instead
keys off the column's declared type, and even so still has open issues for
edge cases like `timestamp with time zone`. There is no clever parser that
solves this — every mature driver converged on "use the schema's declared
type, and be explicit about which convention you support," not "guess."
**Consequences:** Columns storing dates as REAL or INTEGER will not be
recognized as datetimes and will surface as their raw numeric type until
explicitly supported. This is a deliberate scope boundary, not an oversight —
tracked as [issue #7](https://github.com/zkarachiwala/turso-efcore/issues/7)
under Milestone 1.
