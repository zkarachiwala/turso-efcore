# Contributing to Turso.Data

## Where things live

- [`roadmap.md`](roadmap.md) — the milestone plan: scope, sequencing, and each
  milestone's "done when" criteria. Source of truth for *what's planned*.
- [`docs/architecture-decisions.md`](docs/architecture-decisions.md) — ADR log,
  the "why" behind design choices.
- [`docs/tech-debt.md`](docs/tech-debt.md) — known limitations and deferred work.
- [`CLAUDE.md`](CLAUDE.md) — build commands, architecture, and coding
  conventions.

Issues and PRs should **link to** these docs, not restate their content —
duplicated status drifts out of sync fast.

## Linking an issue to a milestone

Use GitHub's native **Milestone** field on the issue, not a label. Each
milestone in `roadmap.md` (0–6) has a matching GitHub Milestone with the same
title (e.g. `Milestone 1 — Bare connection layer`), whose description links
back to the corresponding `roadmap.md` section. A milestone is closed on
GitHub once its `roadmap.md` "done when" criterion is actually met and
verified — not before.

## Labels

Labels describe the *kind* of issue, not which milestone it belongs to:

- `bug`, `enhancement`, `documentation`, `question` — standard GitHub defaults
- `tech-debt` — resolves a specific item in `docs/tech-debt.md`
- `good first issue`, `help wanted` — standard GitHub defaults

## Sub-issues

When a milestone's work is really a checklist of separately-closeable tasks
(e.g. several distinct things to verify against a live database), open one
parent tracking issue for the milestone and break the work into GitHub
sub-issues under it. Give each sub-issue the same GitHub Milestone as its
parent.

## Pull requests

- Reference the issue(s) it closes with `Closes #N` in the PR body.
- CI (`.github/workflows/build.yml`) must pass — build, test, and
  `dotnet format --verify-no-changes` — before merge; this is enforced by
  branch protection on `main`.
