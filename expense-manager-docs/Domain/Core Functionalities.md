# Core Functionalities

Catalogue of the expense manager's features, each tagged by implementation status and grounded in the code. See [[Ubiquitous Language]] and [[Domain Invariants]].

**Legend:** ✅ Implemented · 🟡 WIP / partial · ⛔ Planned (not started)

## Wallets

- ✅ **Create a wallet**: a `User` can add a wallet, capped at 3, rejecting duplicates. _Domain only_ (`User.CreateWallet`); not persisted or exposed via API.
- 🟡 **Name a wallet** `Wallet` now has a required `Name`. Default wallets (`Card`, `Cash`) are not seeded yet.

## Expenses

- ✅ **Log an expense**: creates a validated `Expense` (amount > 0, 2 decimals) against a wallet. _Domain only_ (`User.LogExpense` → `Expense.CreateExpense`).
- ⛔ **Expense date / description**: `Expense` has no date or description yet (the fields are commented out).
- 🟡 **Expense Types (`Food`, `Shopping`, `Other`)**: `ExpenseType` aggregate exists with default names; not persisted or seeded yet.

## Income

- 🟡 **Log income**: an `Income` value object exists (amount, date, description) but there is **no `User.LogIncome`** method wiring it to the aggregate.
- 🟡 **Income Types (`Salary`, `Other`)**: `IncomeType` aggregate exists with default names; not persisted or seeded yet.

## Transfers and loans

- 🟡 **Transfer between wallets** (optional fee): `Transfer` aggregate exists (domain only); not persisted or exposed.
- 🟡 **Loan** (`Borrowed` / `Lent`) with repayments: `Loan` + `Repayment` aggregate exists, outstanding and settled computed (domain only); not persisted or exposed.

## Users & authentication

- 🟡 **Sign up**: `POST /api/User/signup` exists but is a stub (`Ok()` after a delay); no user is created.
- 🟡 **Sign in**: `POST /api/User/signin` → `UserSignInCommand` → handler looks the user up by email and then throws `NotImplementedException`. Also, `User` is **not EF-mapped**,
  so the lookup cannot succeed. Non-functional.

## Cross-cutting status

- ⛔ **Persistence of the expense domain**: only the deprecated `Contributor` aggregate is EF-mapped. `User`, `Wallet`, `Expense`, `Income` have **no `DbSet` or EF configuration**,
  so nothing in the real domain is saved. This is the single biggest gap.
- ✅ **Reference CRUD pattern**: a full, working end-to-end slice exists for the deprecated `Contributor` (aggregate → use cases → EF repo → tests) to mirror when building the real features. See [[Decisions]].

## Documented follow-ups (not done in the cleanup pass)

1. Map `User` (and owned `Wallet`/`Expense`/`Income`) in `AppDbContext` so sign-in and logging can actually persist.
2. Give `Wallet` a name and seed the default wallets, expense types and income types.
3. Implement `User.LogIncome` and complete the sign-up / sign-in handlers.
4. Add real HTTP endpoints + functional tests for wallet/expense/income once persisted.
