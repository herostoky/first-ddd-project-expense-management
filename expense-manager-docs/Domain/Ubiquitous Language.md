# Ubiquitous Language

The shared vocabulary for the expense manager. Terms in `code font` map to types in `ExpenseManagement.Core`. This supersedes the original `docs/ubiquitous_language/v1.0.0.txt` and is
reconciled with the actual code and the **personal-finance** scope (see [[Decisions]]).

> [!info] Scope
> This is a **personal** expense tracker: one person records their own money in and out. It is **not** a corporate expense/reimbursement system, see _Variants_ and [[Domain Invariants]].

## Core terms

| Term             | Meaning                                                                                        | In code                                    |
| ---------------- | ---------------------------------------------------------------------------------------------- | ------------------------------------------ |
| **User**         | A person who owns wallets and records money movements. The aggregate root.                     | `User` (`UserAggregate`, `IAggregateRoot`) |
| **Wallet**       | A place money is held (e.g. a card or cash). A `User` may hold at most **3**.                  | `Wallet`, `User.MaxWalletNumber = 3`       |
| **Expense**      | Money leaving a wallet: an amount spent at a point in time.                                    | `Expense`                                  |
| **Income**       | Money entering a wallet: an amount received at a point in time.                                | `Income`                                   |
| **Amount**       | A `decimal` monetary value. Must be **greater than zero** and limited to **2 decimal places**. | `Expense.AmountDecimalPrecision = 2`       |
| **Expense Type** | The category of an expense (e.g. Food, Shopping, Other).                                       | _planned_                                  |
| **Income Type**  | The category of an income (e.g. Salary, Other).                                                | _planned_                                  |
| **Log**          | The act of recording an expense or income against a wallet.                                    | `User.LogExpense(...)`                     |

## Default values (intended)

- **Wallets:** `Card`, `Cash`.
- **Expense Types:** `Food`, `Shopping`, `Other`.
- **Income Types:** `Salary`, `Other`.

These defaults are specified in the language but **not yet modelled** (`Wallet` has no name, and types do not exist yet), see [[Core Functionalities]].

## Variants & synonyms

- **`Contributor`**: a term from the Ardalis template, **deprecated** and _not_ part of this language. All such code is marked `[Obsolete]` and kept only as reference (see [[Decisions]]).
- **Wallet** ≈ _Account_, "Wallet" is the canonical term here; avoid "Account" to prevent confusion with sign-in accounts.
- **Expense Type** / **Income Type** are the canonical terms for categorising entries; do not use "Category".
- **Log** ≈ _Record / Add_, prefer "Log an expense".

## Out of scope (corporate variant, future)

The original `domain_invariants` doc described a _corporate_ expense system. Those concepts are **not** part of the current language and are parked as a possible future variant:

- Monthly/category **budgets** and allocation limits.
- **Reimbursement** rules and per-category reimbursement limits.
- **Manager approval** for high-value expenses.

See [[Domain Invariants]] for how these are separated from the rules that are actually in force.
