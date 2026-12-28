# Project Structure

The solution (`ExpenseManagement.slnx`) after the cleanup pass. Clean Architecture layering: dependencies point inward toward `Core`.

## `src/`

| Project             | Responsibility                                                                                                                                                                                                                                     |
| ------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| **Core**            | Domain model. Aggregates: `User` (+ `Wallet`), `Expense`, `Income`, `ExpenseType`, `IncomeType`, `Transfer`, `Loan` (+ `Repayment`); `Money` / `Currency` value objects; deprecated `ContributorAggregate` reference. Depends on nothing internal. |
| **UseCases**        | Application layer: MediatR handlers. `Users/SignIn` + the deprecated `Contributors/*` CQRS slices. → Core                                                                                                                                          |
| **Infrastructure**  | EF Core (Sqlite + SqlServer), repositories (`EfRepository`), email senders, `SeedData`, migrations. → Core, UseCases                                                                                                                               |
| **Contracts**       | API request/response DTOs. → Shared                                                                                                                                                                                                                |
| **Shared**          | Small shared helpers (`StringExtension`).                                                                                                                                                                                                          |
| **Api**             | The HTTP host: ASP.NET Core controllers + MediatR + OpenAPI/Scalar + Serilog + Aspire service defaults. → Contracts, Infrastructure, ServiceDefaults, UseCases                                                                                     |
| **ServiceDefaults** | Aspire shared defaults: OpenTelemetry, health checks, service discovery, HTTP resilience.                                                                                                                                                          |
| **AspireHost**      | Aspire app host; orchestrates the `api` resource. → Api, ServiceDefaults                                                                                                                                                                           |

## `tests/`

| Project              | Covers                                                                                                                                         |
| -------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------- |
| **UnitTests**        | Domain: `Money`, `Wallet`, `Expense`, `Income`, `ExpenseType`, `IncomeType`, `Transfer`, `Loan` + a `CreateContributorHandler` reference test. |
| **IntegrationTests** | `EfRepository` against the (reference) `Contributor` aggregate.                                                                                |
| **FunctionalTests**  | `Api` HTTP endpoints via `WebApplicationFactory` (user sign-up, `/health`).                                                                    |
| **AspireTests**      | Asserts the app host model exposes `api` (and not the removed `web`).                                                                          |

## Notable removals

- **`Web`** (FastEndpoints) the template's second HTTP stack; removed in favour of the controller-based **Api**. See [[Decisions]].
- Dead `ToDoItem` unit tests, a stray `SQLite` package, committed `database.sqlite` / `log*.txt`, and the vendored copy of the Ardalis template under `docs/`.
