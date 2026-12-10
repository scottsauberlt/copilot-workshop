# AGENTS.md

HR Employee Management app for a GitHub Copilot workshop. It uses .NET 11, Blazor WebAssembly, minimal APIs, EF Core, and SQLite.

## Layout

- `src/HrApp`: the ASP.NET Core host. It serves the WASM app and the `/api` endpoints.
  - `Data/`: entities, `HrDbContext`, and seed data.
  - `Endpoints/`: one `Map*Endpoints` extension per resource. Log messages go in `Log.cs`.
- `src/HrApp.Client`: the Blazor WebAssembly UI.
  - `Pages/`: the pages.
  - `Services/`: typed `HttpClient` API clients that return `ApiResult`.
- `src/HrApp.Shared`: DTOs and DataAnnotations edit models shared by the client and server.
- `tests/HrApp.Tests`:
  - `Api/`: `WebApplicationFactory` integration tests.
  - `Client/`: bUnit component tests (base class `ComponentTestBase`).
- `docs/adr`: architecture decision records.

## Commands

```bash
dotnet run --project src/HrApp                 # run the app at http://localhost:5197
dotnet build                                   # warnings are errors
dotnet test                                    # all tests (xUnit v3 on Microsoft.Testing.Platform)
dotnet format --verify-no-changes              # CI fails if formatting is off
```

## Conventions

- Add or update tests for every behavior change. Use API tests for endpoints and bUnit tests for pages.
- Don't add `Version` attributes to `PackageReference`. Set versions in `Directory.Packages.props`, then run `dotnet restore` and commit the `packages.lock.json` changes.
- Validate input with DataAnnotations on the shared edit models. Check uniqueness and other rules on the server, and return `ValidationProblem`.
- The database is created with `EnsureCreated` (no migrations). After changing an entity, delete `hrapp.db`.
- SQLite can't order or sum `decimal` columns in SQL. Do that work in memory.
- Never commit `*.db` files or secrets.
