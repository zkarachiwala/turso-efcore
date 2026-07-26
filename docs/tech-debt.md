# Tech Debt

Register of known compromises we're accepting *even after* the milestone
that contains them is considered done — not a general backlog. If an item
is just unfinished work blocking a milestone's own "done when" criterion
(see `roadmap.md`), it belongs as a GitHub issue under that milestone, not
here. `Milestone` is where it's scheduled to be paid down.

| Item | Description | Fix | Milestone |
|---|---|---|---|
| No connection pooling | Each `TursoConnection.Open()` creates a fresh `HttpClient`/stream via `new HttpClient()` — the well-documented .NET anti-pattern of one `HttpClient` per connection instead of a shared one, which exhausts sockets under load. Milestone 1 is considered done without fixing this. | Switch `HranaPipelineClient` to accept an `HttpClient`/`IHttpClientFactory` rather than constructing its own. | Milestone 4 |
| No retry/backoff | No handling for transient network errors on Hrana requests. Accepted as-is through Milestones 1-3. | Add a retry/backoff policy around `HranaPipelineClient` requests. | Milestone 4 |
| Positional parameters only | `TursoParameterCollection.ToPositionalValues()` ignores `ParameterName`, even though the Hrana wire format supports `named_args`. Accepted as-is through Milestones 1-3. | Support `named_args` and named parameter binding. | Milestone 4 |
