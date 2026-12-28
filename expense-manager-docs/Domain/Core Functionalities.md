# Core Functionalities

Feature catalogue for the expense manager, grounded in the [[Domain Model]] and [[Ubiquitous Language]].
Intended as the basis for **UI mockups**: the UI can be designed for the whole set; the status tag
only shows how far each feature is in the back end today.

**Status:** (Done) modelled in the domain, (Partial) partially there, (Planned) not modelled yet.

> [!info] Everything is per-user
> A signed-in user only ever sees and touches their own wallets, entries, transfers and loans.
> All screens are behind sign-in.

## Account and access

- **(Partial)** Sign up with email and password. _Stub endpoint exists; no user created yet._
- **(Partial)** Sign in with email and password. _Endpoint exists; handler incomplete._
- **(Planned)** Sign out.
- **(Planned)** On first sign-up, seed the defaults: wallets `Card`, `Cash`; expense types `Food`, `Shopping`, `Other`; income types `Salary`, `Other`.

## Wallets

- **(Planned)** See all wallets with their balance (a wallet balance may be negative). _Balance is a derived read model._
- **(Done)** Add a wallet (name required; at most **3** per user). _Domain: `User.CreateWallet`._
- **(Planned)** Rename a wallet.
- **(Planned)** Remove a wallet.

## Expense types and income types

- **(Planned)** See my expense types / income types.
- **(Done)** Add an expense type / income type (a name). _Domain: `ExpenseType` / `IncomeType`._
- **(Planned)** Rename a type.
- **(Planned)** Remove or archive a type (archive preferred, so existing entries keep their type).

## Expenses

- **(Done)** Log an expense: amount, wallet, expense type. _Domain: `User.LogExpense`; amount must be > 0, 2 decimals._
- **(Planned)** Date and note on an expense (not modelled yet; `Expense` currently has amount, wallet and type only).
- **(Planned)** See my expenses (history; filter by wallet, type, period).
- **(Planned)** Edit or delete an expense.

## Income

- **(Partial)** Log income: amount, wallet, income type, date, description. _`Income` type exists; no `User.LogIncome` wiring yet._
- **(Planned)** See my income (history; filter by wallet, type, period).
- **(Planned)** Edit or delete an income.

## Transfers

- **(Done)** Make a transfer between two wallets: amount, optional fee, date. _Domain: `Transfer`; wallets must differ._
- **(Planned)** See my transfers (history).
- **(Planned)** Edit or delete a transfer.

## Loans

- **(Done)** Open a loan: direction (`Borrowed` or `Lent`), contact, amount, wallet, date. _Domain: `Loan.Open`._
- **(Done)** Record a repayment against a loan: amount, date, wallet (cannot exceed what is still owed). _Domain: `Loan.AddRepayment`._
- **(Done)** See a loan's state: amount, outstanding, settled or not, and its repayment history. _Domain: computed `Outstanding` / `IsSettled`._
- **(Planned)** See my loans (list; filter by open or settled, by direction).
- **(Planned)** Edit or delete a loan.

## Overview and reporting

- **(Planned)** Dashboard: balance per wallet and overall.
- **(Planned)** Spending by expense type and income by income type, over a chosen period.
- **(Planned)** Fees total (derived from transfer fees; a transfer fee is not a separate expense, see [[Domain Model]]).

## Settings

- **(Planned)** Currency: one currency for now (`MUR`); the model already carries currency so more can be added later.

## Back-end status (for the team, not the UI)

- **Domain is fully modelled**: `User`, `Wallet`, `Expense`, `Income`, `ExpenseType`, `IncomeType`, `Transfer`, `Loan` + `Repayment`, with the `Money` / `Currency` value objects. All unit-tested.
- **Persistence is added per feature as we build it.** Today only the deprecated `Contributor` reference is EF-mapped;
  the expense domain is not saved yet, and there are no HTTP endpoints for it beyond the sign-up / sign-in stubs.
- **Derived views** (wallet `Balance`, loan `Outstanding`, histories, reporting) are read models to be built alongside their screens.
