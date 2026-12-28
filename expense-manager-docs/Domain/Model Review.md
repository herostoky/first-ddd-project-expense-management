# Model Review (DDD and Clean Architecture)

Findings from reviewing the [[Domain Model]] against the Dometrain courses "Getting Started" and
"Deep Dive: Domain-Driven Design" and "Deep Dive: Clean Architecture in .NET". These are potential
enhancements, **not yet applied**. Ordered by importance. Status tags: (Open), (Quick), (Backlog), (Decision).

## Open findings

### 1. `Wallet` is referenced from outside its aggregate (Decision)

`Wallet` is a nested entity inside `User` (to enforce "max 3 wallets"), but `Expense`, `Income`,
`Transfer` and `Loan` all hold a `WalletId` that points at it. DDD forbids referencing a nested
entity from another aggregate: a nested entity's Id is only guaranteed unique within its parent,
so a system-wide `WalletId` reference is unsafe. The rule: if a nested entity needs to be
referenced by multiple aggregates, that is a signal to promote it to its own aggregate root.

- Course: [Reference Between Domain Models](https://dometrain.com/take/course/getting-started-domain-driven-design-ddd-2731785/reference-between-domain-models-54123407/)
- Possible fix: promote `Wallet` to its own aggregate root (holding a `UserId`); move the "max 3"
  rule to the use case (count the user's wallets before creating). This reverses an earlier
  deliberate choice to keep `Wallet` inside `User`, so weigh the lost atomic guarantee (negligible
  for a single-user tracker) against the cleaner boundaries.

### 2. `Expense` and `Income` are not marked `IAggregateRoot` (Quick)

Every other root (`User`, `ExpenseType`, `IncomeType`, `Transfer`, `Loan`) implements
`IAggregateRoot`; `Expense` and `Income` do not. They are aggregate roots, so add the marker.

### 3. Raw `Guid` IDs vs strongly typed IDs (Backlog)

The course recommends wrapping IDs in value objects (`WalletId`, `ExpenseTypeId`, ...) so you
cannot accidentally pass the wrong Id type. We use raw `Guid` everywhere. It is a broad refactor
(every aggregate plus tests), so do it incrementally if at all.

- Course: [Reference Between Domain Models](https://dometrain.com/take/course/getting-started-domain-driven-design-ddd-2731785/reference-between-domain-models-54123407/)

### 4. Entities have no identity equality (Backlog, minor)

`Wallet` and `Repayment` are plain classes with a `Guid Id`; two instances with the same Id are
not equal. Consider an `Entity` base that gives identity equality. Note Ardalis `EntityBase` is
`int`-based, so a custom `Guid` base would be needed.

### 5. No domain events (Backlog)

Aggregates raise no domain events. Clean Architecture uses past-tense events (`ExpenseLogged`,
`LoanOpened`, `RepaymentRecorded`) dispatched after persistence to decouple side effects. The
natural trigger to introduce them is the `Balance` projection or notifications.

- Course: [The Domain Events Pattern](https://dometrain.com/take/course/deep-dive-clean-architecture-in-dotnet-2732117/the-domain-events-pattern-54132627/)

## Already aligned (no change needed)

- Small aggregates; aggregates reference each other by Id (not object references).
- `Money` / `Currency` are immutable value objects with structural equality and self-validation.
- `Repayment` is correctly nested in `Loan`; nothing references it from outside.
- Factory methods with guard clauses; invariants enforced inside the aggregates.

See [[Domain Model]], [[Domain Invariants]] and [[Ubiquitous Language]] for the current state.
