using ExpenseManagement.Core.ValueObjects;

namespace ExpenseManagement.Core.LoanAggregate;

/// <summary>
/// A payback against a <see cref="Loan"/>. An entity inside the Loan aggregate; it is only
/// ever created by <see cref="Loan.AddRepayment"/>.
/// </summary>
public class Repayment
{
  public Guid Id { get; }
  public Money Amount { get; }
  public DateOnly Date { get; }
  public Guid WalletId { get; }

  internal Repayment(Guid id, Money amount, DateOnly date, Guid walletId)
  {
    Id = id;
    Amount = amount;
    Date = date;
    WalletId = walletId;
  }
}
