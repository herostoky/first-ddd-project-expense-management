# Domain Invariants

Rules the domain must always uphold. Reconciled from `docs/domain_invariants/v1.0.0.txt` against the current code and the **personal-finance** scope (see [[Ubiquitous Language]]). Each rule is tagged with whether it is **enforced in code today**.

## In force (personal scope)

### Amount

- **Positive amount** — an `Expense` amount must be **greater than zero**; zero or negative is invalid. ✅ _Enforced_ in `Expense.CreateExpense` (`ArgumentOutOfRangeException`).
- **Amount precision** — at most **2 decimal places**. ✅ _Enforced_ in `Expense.CreateExpense` (`AmountDecimalPrecision = 2`).

### Wallet

- **Wallet limit** — a `User` may hold at most **3** wallets. ✅ _Enforced_ in `User.CreateWallet` (`MaxWalletNumber`).
- **No duplicate wallet** — the same wallet cannot be added twice to a user. ✅ _Enforced_ in `User.CreateWallet`.

### Access control

- **Users only touch their own data** — a user may only read/modify/delete their own wallets, expenses and income. ⚠️ _Intended, not yet enforced_ (no persistence or auth wiring yet — see [[Core Functionalities]]).

## Intended but not yet enforced

- **Valid expense date** — an expense date cannot be in the future. ⛔ _Not modelled_ (`Expense` has no date field yet; `Income` does).
- **No duplicate expense** — same category + amount should not be logged twice on the same date for the same user. ⛔ _Not modelled_.

## Out of scope — corporate variant (future)

These come from the original invariants doc but describe a **corporate** expense system, not this personal tracker. Parked as a possible future [[Ubiquitous Language|variant]]:

- **Budgeting** — total monthly expenses ≤ monthly budget; expense ≤ category budget; cannot allocate more than available funds.
- **Approval** — expenses above a threshold require manager approval.
- **Reimbursement** — only certain categories are reimbursable; per-category reimbursement limits.

> [!warning] Known model inconsistency
> `Expense.Amount` is currently a `double` while `Income.Amount` is a `decimal`. Money should be `decimal` everywhere; unifying this is a documented follow-up (see [[Core Functionalities]]).
