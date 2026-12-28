# Core Functionalities

Feature catalogue for the expense manager, grounded in the [[Domain Model]] and [[Ubiquitous Language]].
Intended as the basis for **UI mockups**: the UI can be designed for the whole set; the status tag
only shows how far each feature is in the back end today.

**Status:** ✅ modelled in the domain · 🟡 partial · ⛔ planned (not modelled yet)

> [!info] Everything is per-user
> A signed-in user only ever sees and touches their own wallets, entries, transfers and loans.
> All screens are behind sign-in.

## Account and access

- 🟡 **Sign up** with email and password. _Stub endpoint exists; no user created yet._
- 🟡 **Sign in** (email and password). _Endpoint exists; handler incomplete._
- ⛔ **Sign out.**
- ⛔ **On first sign-up, seed the defaults**: wallets `Card`, `Cash`; expense types `Food`, `Shopping`, `Other`; income types `Salary`, `Other`.

## Wallets

- ⛔ **See all wallets with their balance** (a wallet balance may be negative). _Balance is a derived read model._
- ✅ **Add a wallet** (name required; at most **3** per user). _Domain: `User.CreateWallet`._
- ⛔ **Rename a wallet.**
- ⛔ **Remove a wallet.**

## Expense types and income types

- ⛔ **See my expense types / income types.**
- ✅ **Add an expense type / income type** (a name). _Domain: `ExpenseType` / `IncomeType`._
- ⛔ **Rename a type.**
- ⛔ **Remove or archive a type** (archive preferred, so existing entries keep their type).

## Expenses

- ✅ **Log an expense**: amount, wallet, expense type. _Domain: `User.LogExpense`; amount must be > 0, 2 decimals._
- ⛔ **Date and note on an expense** (not modelled yet; `Expense` currently has amount, wallet and type only).
- ⛔ **See my expenses** (history; filter by wallet, type, period).
- ⛔ **Edit or delete an expense.**

## Income

- 🟡 **Log income**: amount, wallet, income type, date, description. _`Income` type exists; no `User.LogIncome` wiring yet._
- ⛔ **See my income** (history; filter by wallet, type, period).
- ⛔ **Edit or delete an income.**

## Transfers

- ✅ **Make a transfer** between two wallets: amount, optional fee, date. _Domain: `Transfer`; wallets must differ._
- ⛔ **See my transfers** (history).
- ⛔ **Edit or delete a transfer.**

## Loans

- ✅ **Open a loan**: direction (`Borrowed` or `Lent`), contact, amount, wallet, date. _Domain: `Loan.Open`._
- ✅ **Record a repayment** against a loan: amount, date, wallet (cannot exceed what is still owed). _Domain: `Loan.AddRepayment`._
- ✅ **See a loan's state**: amount, outstanding, settled or not, and its repayment history. _Domain: computed `Outstanding` / `IsSettled`._
- ⛔ **See my loans** (list; filter by open or settled, by direction).
- ⛔ **Edit or delete a loan.**

## Overview and reporting

- ⛔ **Dashboard**: balance per wallet and overall.
- ⛔ **Spending by expense type** and **income by income type**, over a chosen period.
- ⛔ **Fees total** (derived from transfer fees; a transfer fee is not a separate expense, see [[Domain Model]]).

## Settings

- ⛔ **Currency**: one currency for now (`MUR`); the model already carries currency so more can be added later.

## Back-end status (for the team, not the UI)

- **Domain is fully modelled**: `User`, `Wallet`, `Expense`, `Income`, `ExpenseType`, `IncomeType`, `Transfer`, `Loan` + `Repayment`, with the `Money` / `Currency` value objects. All unit-tested.
- **Persistence is added per feature as we build it.** Today only the deprecated `Contributor` reference is EF-mapped;
  the expense domain is not saved yet, and there are no HTTP endpoints for it beyond the sign-up / sign-in stubs.
- **Derived views** (wallet `Balance`, loan `Outstanding`, histories, reporting) are read models to be built alongside their screens.
