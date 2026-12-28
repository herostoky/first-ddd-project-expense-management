# Changelog

All notable changes to this project are documented here.
Format based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project aims to follow [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Added

- `Money` and `Currency` value objects in `Core` (foundation for amounts; single currency for now).
- `ExpenseType` and `IncomeType` aggregates in `Core`, each with its default names (Food/Shopping/Other, Salary/Other).
- `Transfer` aggregate in `Core` (wallet-to-wallet move with an optional fee).
- `Loan` + `Repayment` aggregate in `Core` (borrowed or lent, repaid over time; outstanding and settled computed).

### Changed

- `Expense` amount is now a `Money` value object (was a `double`); the 2 decimal places rule lives in `Money`, and `Expense` keeps the "greater than zero" rule.
- `Income` amount is now a `Money` value object (was a `decimal`).
- `Wallet` now carries a required `Name`; `User.CreateWallet` no longer auto-creates a nameless wallet.
- `Expense` and `Income` now reference their type (`ExpenseTypeId` / `IncomeTypeId`), required to be non-empty.

## [0.1.0] - 2026-12-26

### Added

- Obsidian documentation vault under `expense-manager-docs/` (ubiquitous language, domain invariants, core functionalities, project structure, decisions, setup).
- Functional tests for the `Api` (user sign-up, `/health`) and an Aspire app-host model test.
- `CLAUDE.md` working agreement and this changelog.

### Changed

- Migrated all projects to **.NET 10** (LTS) and bumped the package stack accordingly (EF Core and ASP.NET Core 10.0.16, Ardalis.Specification 10, Aspire 17, OpenTelemetry 1.22).
- Pinned `Ardalis.SharedKernel` to **3.0.1** (last MediatR-based release) and standardised the use cases on MediatR `IRequest` / `IRequestHandler`.
- Rewired the Aspire app host to the single `api` resource and wired `AddServiceDefaults()` into the `Api`.
- Migrated the solution from `.sln` to the **`.slnx`** format.

### Removed

- The FastEndpoints `Web` project (consolidated onto the controller-based `Api`).
- Dead `ToDoItem` tests, a stray `SQLite` package, committed `database.sqlite` and `log*.txt`, the vendored Ardalis template under `docs/`, and the per-project template READMEs.

### Deprecated

- The template `Contributor` aggregate and its use cases, marked `[Obsolete]` and kept only as a reference pattern.

### Fixed

- Scalar API reference no longer assigns a duplicate endpoint name (Scalar 3.x), which had caused every request to return HTTP 500.
- Cleared NuGet audit vulnerabilities (MailKit, OpenTelemetry, Aspire dashboard, YamlDotNet) so the build passes under `TreatWarningsAsErrors`.
