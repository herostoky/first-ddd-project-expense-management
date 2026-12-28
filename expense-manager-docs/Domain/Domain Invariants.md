# Domain Invariants

Rules the domain must always uphold. Reconciled from `docs/domain_invariants/v1.0.0.txt` against the current code and the
**personal-finance** scope (see [[Ubiquitous Language]] and [[Domain Model]]). Each rule is tagged with whether it is **enforced in code today**.

## In force (personal scope)

### Amount and money

- **Positive amount**: an entry amount (`Expense`, `Income`, `Transfer`, `Loan`, `Repayment`) must be **greater than zero**. ✅ _Enforced_ in each aggregate's factory.
- **Amount precision**: a `Money` value is limited to **2 decimal places**. ✅ _Enforced_ in `Money` (`MaxDecimalPlaces = 2`).

### Wallet

- **Wallet limit**: a `User` may hold at most **3** wallets. ✅ _Enforced_ in `User.CreateWallet` (`MaxWalletNumber`).
- **No duplicate wallet**: the same wallet cannot be added twice to a user. ✅ _Enforced_ in `User.CreateWallet`.
- **Wallet name required**. ✅ _Enforced_ in `Wallet.CreateWallet`.

### Types

- **Type name required** (`ExpenseType`, `IncomeType`). ✅ _Enforced_ in the factory.
- **Unique type name per user**. ⚠️ _Intended, application-level_ (needs to see the user's other types), not enforced in the aggregate.

### Transfer

- **Wallets must differ** (from ≠ to), amount **> 0**, fee (if present) **not negative**. ✅ _Enforced_ in `Transfer.Create`.
- **Both wallets belong to the same user**. ⚠️ _Intended, use-case level_ (the aggregate only holds wallet IDs).

### Loan

- **Contact required, amount > 0**. ✅ _Enforced_ in `Loan.Open`.
- **Repayment > 0 and cannot exceed the outstanding amount** (so `sum(repayments) <= amount`). ✅ _Enforced_ in `Loan.AddRepayment`.
- **Outstanding = amount - sum(repayments); settled when it reaches zero**. ✅ _Computed_, not stored.

### Access control

- **Users only touch their own data**: a user may only read/modify/delete their own wallets, entries, transfers and loans. ⚠️ _Intended, not yet enforced_ (no persistence or auth wiring yet, see [[Core Functionalities]]).

## Intended but not yet enforced

- **Valid expense date**: an expense date cannot be in the future. ⛔ _Not modelled_ (`Expense` has no date field yet).
- **No duplicate expense**: same expense type + amount should not be logged twice on the same date for the same user. ⛔ _Not modelled_.

## Out of scope, corporate variant (future)

These come from the original invariants doc but describe a **corporate** expense system, not this personal tracker. Parked as a possible future [[Ubiquitous Language|variant]]:

- **Budgeting**: total monthly expenses ≤ monthly budget; expense ≤ category budget; cannot allocate more than available funds.
- **Approval**: expenses above a threshold require manager approval.
- **Reimbursement**: only certain categories are reimbursable; per-category reimbursement limits.

> [!note] Money type
> All monetary amounts are a `Money` value object (a `decimal` value in a `Currency`); the 2-decimal-places rule lives in `Money`.
> Balances may be negative, so `Money` itself is sign-neutral.
