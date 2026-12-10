# 0002: SQLite with EnsureCreated and seed data

Status: Accepted

## Context

Workshop attendees need a database without installing a server or running migrations.

## Decision

- Use EF Core with SQLite (`hrapp.db`).
- On startup, create the schema with `EnsureCreated` and insert seed data if the database is empty.

## Consequences

- No setup is needed. To reset, delete `hrapp.db`.
- After a schema change, delete the database file. If the app ever needs to keep real data, switch to migrations.
- SQLite can't translate `decimal` ordering or sums, so that work happens in memory.
