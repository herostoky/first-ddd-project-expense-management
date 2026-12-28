# Domain Model

The target model for the expense domain: aggregate roots, entities, and value objects, and how they relate. Uses the terms from [[Ubiquitous Language]] and the rules in [[Domain Invariants]].

> [!note] Target, not current code
> This is the model we are designing towards. The code today is thinner (see [[Core Functionalities]]). Update this note in the same change whenever the model changes.

## Notation

- `<<Aggregate Root>>` is a consistency boundary, loaded and saved as a unit.
- `<<Entity>>` lives inside a root and is never referenced directly by another root.
- `<<Value Object>>` has no identity; compared by value.
- `*--` composition: owned, part of the aggregate.
- `..>` reference by Id: points at another aggregate by its identifier, not a hard object link.

## Schema

```mermaid
classDiagram
    class User {
        <<Aggregate Root>>
        +Guid Id
        +EmailAddress Email
        +PasswordHash Password
    }
    class Wallet {
        <<Entity>>
        +Guid Id
        +string Name
    }
    class ExpenseType {
        <<Aggregate Root>>
        +Guid Id
        +Guid UserId
        +string Name
    }
    class IncomeType {
        <<Aggregate Root>>
        +Guid Id
        +Guid UserId
        +string Name
    }
    class Expense {
        <<Aggregate Root>>
        +Guid Id
        +Guid UserId
        +Guid WalletId
        +Guid ExpenseTypeId
        +Money Amount
        +DateOnly OccurredOn
    }
    class Income {
        <<Aggregate Root>>
        +Guid Id
        +Guid UserId
        +Guid WalletId
        +Guid IncomeTypeId
        +Money Amount
        +DateOnly ReceivedOn
    }
    class Transfer {
        <<Aggregate Root>>
        +Guid Id
        +Guid UserId
        +Guid FromWalletId
        +Guid ToWalletId
        +Money Amount
        +Money? Fee
        +DateOnly OccurredOn
    }
    class Loan {
        <<Aggregate Root>>
        +Guid Id
        +Guid UserId
        +Guid WalletId
        +LoanDirection Direction
        +string Contact
        +Money Amount
        +DateOnly OpenedOn
    }
    class Repayment {
        <<Entity>>
        +Guid Id
        +Money Amount
        +DateOnly Date
        +Guid WalletId
    }
    class Money {
        <<Value Object>>
        +decimal Value
        +Currency Currency
    }
    class Currency {
        <<Value Object>>
        +string Code
    }
    class EmailAddress {
        <<Value Object>>
        +string Value
    }
    class LoanDirection {
        <<enumeration>>
        Borrowed
        Lent
    }

    User "1" *-- "1..3" Wallet : owns
    User *-- EmailAddress
    Money *-- Currency

    Expense *-- Money
    Income *-- Money
    Transfer *-- Money
    Loan *-- Money
    Loan *-- "0..*" Repayment
    Loan --> LoanDirection
    Repayment *-- Money

    Expense ..> User : userId
    Expense ..> Wallet : walletId
    Expense ..> ExpenseType : expenseTypeId
    Income ..> User : userId
    Income ..> Wallet : walletId
    Income ..> IncomeType : incomeTypeId
    ExpenseType ..> User : userId
    IncomeType ..> User : userId
    Transfer ..> User : userId
    Transfer ..> Wallet : fromWalletId
    Transfer ..> Wallet : toWalletId
    Loan ..> User : userId
    Loan ..> Wallet : walletId
    Repayment ..> Wallet : walletId
```

## Read model (not an aggregate)

**Balance** per wallet is derived from every movement that touches it, and is **allowed to go negative** (projection, never a stored invariant):

- Income into the wallet: `+`
- Expense from the wallet: `-`
- Transfer: `-(amount + fee)` on the source wallet, `+amount` on the destination
- Loan `Borrowed`: `+amount` into the wallet when opened; each `Repayment`: `-` from its wallet
- Loan `Lent`: `-amount` from the wallet when opened; each `Repayment`: `+` into its wallet

## Computed, not stored

- **Loan outstanding** = `Amount - sum(repayments)`; the loan is **settled** when it reaches zero. No stored status field.
- **Balance** (above) is a projection.

## Invariants worth noting

- **Transfer:** `FromWalletId != ToWalletId`, amount `> 0`, fee `>= 0` (absent means no fee), both wallets belong to the same user.
- **Loan:** amount `> 0`, each `Repayment` amount `> 0`, `sum(repayments) <= amount` (no interest in v1).

## Deferred decisions

- **Transfer fee in dashboards:** the fee stays inside `Transfer` (single source of truth for `Balance`).
  Reporting can surface it as a derived "Fees" line; it never becomes a separate `Expense` (double-counting).
- **Loan interest:** out of scope for v1.
