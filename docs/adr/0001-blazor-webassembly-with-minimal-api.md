# 0001: Blazor WebAssembly client hosted by an ASP.NET Core minimal API

Status: Accepted

## Context

The workshop needs a full-stack .NET app that is easy to read and runs with a single `dotnet run`.

## Decision

- `src/HrApp` hosts the Blazor WebAssembly client (`src/HrApp.Client`) and exposes JSON endpoints under `/api`.
- Every page uses `InteractiveWebAssembly` render mode with prerendering off. This keeps one data path: the browser calls the API over HTTP.
- DTOs and validation models live in `src/HrApp.Shared`, so the client and server validate the same way.

## Consequences

- The client depends only on HTTP, and the API can be tested on its own.
- The first page load downloads the WASM runtime. That's acceptable for a workshop app.
