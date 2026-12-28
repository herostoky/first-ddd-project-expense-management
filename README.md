# first-ddd-project-expense-management

A **personal expense manager** built as a first Domain-Driven Design project, on top of the
[Ardalis Clean Architecture template](https://github.com/ardalis/CleanArchitecture).

> Learning-stage project. The expense domain (`User`, `Wallet`, `Expense`, `Income`) is modelled
> but not yet persisted or exposed over HTTP. The template's `Contributor` aggregate is retained
> only as deprecated reference code.

## Tech stack

- **.NET 10** (LTS), C#, ASP.NET Core controllers + **MediatR**
- **EF Core 10** (SQLite / SQL Server), Ardalis `Specification` / `Result` / `SharedKernel`
- **.NET Aspire** app host + service defaults (OpenTelemetry, health checks)
- **xUnit** unit / integration / functional / Aspire tests
- Solution in the **`.slnx`** format

## Getting started

```powershell
dotnet build ExpenseManagement.slnx
dotnet test  ExpenseManagement.slnx

# Run the API (OpenAPI at /openapi/v1.json, Scalar UI at /scalar/v1)
dotnet run --project src/ExpenseManagement.Api

# Or run under the Aspire app host (dashboard + api)
dotnet run --project src/ExpenseManagement.AspireHost
```

## Documentation

Full docs live in the Obsidian vault at [`expense-manager-docs/`](expense-manager-docs/Home.md):
ubiquitous language, domain invariants, core functionalities, project structure and
architecture decisions.
