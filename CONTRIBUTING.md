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

Every checklist item is a flat sub-issue of the parent — including the
first/simplest one (e.g. "verify basic connectivity"). Don't fold one task
into the parent issue's own scope while the rest become sub-issues; that
makes the parent both a wrapper and a task, and it can't close on its own
criterion.

Use GitHub's native sub-issue linking (`gh api .../issues/<parent>/sub_issues`),
not a manual bullet list in the parent's body — GitHub already renders linked
sub-issues with a progress bar. A hand-written list duplicates that and drifts
out of sync as sub-issues are added, closed, or renamed.

## Pull requests

- Reference the issue(s) it closes with `Closes #N` in the PR body.
- CI (`.github/workflows/build.yml`) must pass — build, test, and
  `dotnet format --verify-no-changes` — before merge; this is enforced by
  branch protection on `main`.
