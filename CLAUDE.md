# CLAUDE.md

Personal expense manager, first DDD project on the Ardalis Clean Architecture template.
Docs vault: [expense-manager-docs/](expense-manager-docs/Home.md).

## Rules

- **Never commit or push.** The user validates, commits, and pushes. You may suggest a commit message, nothing more.
- **No em dashes or en dashes** anywhere (docs, comments, commits, changelog). Use commas, colons, parentheses, or two sentences.
- **No emojis** anywhere (docs, comments, commits, changelog). Use plain text, e.g. status tags like (Done) / (Partial) / (Planned).
- **Keep docs current in the same change:**
  feature or status moves to [Core Functionalities](expense-manager-docs/Domain/Core%20Functionalities.md);
  rules to [Domain Invariants](expense-manager-docs/Domain/Domain%20Invariants.md);
  terms to [Ubiquitous Language](expense-manager-docs/Domain/Ubiquitous%20Language.md);
  structure or decisions to [Project Structure](expense-manager-docs/Architecture/Project%20Structure.md) and [Decisions](expense-manager-docs/Architecture/Decisions.md).
- **Keep [CHANGELOG.md](CHANGELOG.md)** updated under `[Unreleased]` (Keep a Changelog format).
- **Build must stay at 0 warnings, 0 errors** (`TreatWarningsAsErrors`), tests green. Target `net10.0`, packages in `Directory.Packages.props`.

## Architecture (match it, do not add a competing style)

- Clean Architecture: dependencies point inward to `Core`; EF, HTTP, email only in `Infrastructure` or `Api`.
- Domain: encapsulated aggregates in `Core` (private setters, factory methods, `Guard`, invariants in the entity; mirror `Expense.CreateExpense`, `User`).
- Use cases: slices in `UseCases/<Feature>/<Action>/` with MediatR `IRequest` / `IRequestHandler` and `Ardalis.Result`.
- Data: `Ardalis.Specification` + EF repo (`IRepository<>` / `IReadRepository<>`); EF mappings as `IEntityTypeConfiguration<>`.
- API: thin controllers in `Api`; DTOs in `Contracts`.
- `Contributor` is `[Obsolete]` reference only: mirror it, never extend or un-deprecate. Do not restore the removed FastEndpoints `Web` stack.

## Build and test

```powershell
dotnet build ExpenseManagement.slnx
dotnet test  ExpenseManagement.slnx
```
