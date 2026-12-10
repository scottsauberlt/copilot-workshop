# copilot-workshop

A small **HR Employee Management** app for a GitHub Copilot workshop, built with **.NET 11** and **Blazor WebAssembly**.

## Features

- **Dashboard** with headcount, active employees, department count, and recent hires
- **Employees**: list, search by name, email, or job title, filter by department, then view, add, edit, or delete
- **Departments**: list with employee counts, then add, edit, or delete. A department that still has employees can't be deleted.
- Validation runs in the browser (DataAnnotations) and on the server (unique email and department name)
- A SQLite database is created and seeded with sample data on first run

## Prerequisites

- [.NET 11 SDK](https://dotnet.microsoft.com/download)

## Run the app

```bash
dotnet run --project src/HrApp
```

Then open the URL shown in the console (for example `http://localhost:5197`).

The database file `hrapp.db` is created in the folder you run the command from. To reset the sample data, delete the file and restart the app.

## Run the tests

```bash
dotnet test
```

- `tests/HrApp.Tests/Api`: integration tests that start the real app in memory with `WebApplicationFactory`. Each test gets its own temporary SQLite database.
- `tests/HrApp.Tests/Client`: [bUnit](https://bunit.dev) component tests that render the Blazor pages against that in-memory API.

The tests use xUnit v3 on Microsoft.Testing.Platform (configured in `global.json`). To collect code coverage, run:

```bash
dotnet test --coverage --coverage-output-format cobertura
```

## Code quality

- Build settings live in `Directory.Build.props`: nullable, warnings as errors, and the recommended .NET analyzers. Code style lives in `.editorconfig`. Check formatting with `dotnet format --verify-no-changes`.
- Package versions are managed centrally in `Directory.Packages.props`, and restores are locked with `packages.lock.json`. After changing a package, run `dotnet restore` and commit the updated lock files.
- GitHub Actions run build, format, tests with coverage, and secret scanning (`ci.yml`), plus CodeQL (`codeql.yml`). Dependabot keeps NuGet packages and Actions up to date.
- [AGENTS.md](AGENTS.md) is a guide for AI coding agents. Architecture decisions are recorded in [docs/adr](docs/adr).

## Project structure

```
HrApp.slnx
src/
  HrApp/             ASP.NET Core host: serves the Blazor app and the JSON API
    Data/            EF Core entities, DbContext, and seed data
    Endpoints/       Minimal API endpoints (/api/employees, /api/departments, /api/dashboard)
  HrApp.Client/      Blazor WebAssembly UI (runs in the browser)
    Pages/           Dashboard, Employees, and Departments pages
    Services/        Typed HttpClient wrappers for the API
  HrApp.Shared/      DTOs and validation models shared by the client and server
tests/
  HrApp.Tests/
    Api/             API integration tests
    Client/          bUnit component tests
docs/adr/            Architecture decision records
```

### How it fits together

```mermaid
flowchart LR
    Browser["Blazor WebAssembly<br/>(HrApp.Client)"] -- "HTTP /api/*" --> Api["Minimal APIs<br/>(HrApp)"]
    Api -- EF Core --> Db[(SQLite<br/>hrapp.db)]
    Shared["HrApp.Shared<br/>DTOs + validation"] -.-> Browser
    Shared -.-> Api
```

## Workshop exercise ideas

1. Add a **phone number** field to employees, end to end (entity, DTO, form, details page, and tests).
2. Add **sorting** to the employee table by clicking the column headers.
3. Add **paging** to `GET /api/employees`.
4. Add a **manager** relationship so an employee can report to another employee.
5. Track **time off requests** with a new entity, API, and pages.
6. Add a **salary by department** report to the dashboard.
7. Add a **bUnit** test for a page you changed, then compare coverage before and after.
