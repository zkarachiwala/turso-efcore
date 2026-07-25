# Architecture Decisions

## ADR-1: No third-party libSQL client dependency
**Decision:** Build directly against the published Hrana v2 HTTP pipeline spec instead of using a community libSQL client.
**Context:** No official Turso/libSQL client exists for .NET. Community options (`libsql-client-dotnet`, `Nelknet.LibSQL`, `bunny-libsql-client`) are small, single-maintainer, or explicitly WIP.
**Consequences:** Full control over the wire protocol, but we own all HTTP/JSON serialization a client library would normally provide, and we're unverified against a live server (see `tech-debt.md`).

## ADR-2: HTTP pipeline transport only, no WebSocket
**Decision:** Use Hrana's HTTP pipeline transport exclusively.
**Context:** Simpler to implement than a WebSocket-based stream; sufficient for a server-side ADO.NET provider.
**Consequences:** Slightly higher per-request overhead than WebSocket transport. Acceptable for now; revisit if a low-latency scenario needs it.
