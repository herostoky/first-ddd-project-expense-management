using ExpenseManagement.Core.ValueObjects;

namespace ExpenseManagement.Core.LoanAggregate;

/// <summary>
/// Money borrowed or lent, repaid over time through <see cref="Repayment"/>s. Outstanding and
/// settled are computed from the repayments, not stored. No interest in v1.
/// </summary>
public class Loan : IAggregateRoot
{
  private readonly List<Repayment> _repayments = [];

  public Guid Id { get; }
  public Guid UserId { get; }
  public Guid WalletId { get; }
  public LoanDirection Direction { get; }
  public string Contact { get; }
  public Money Amount { get; }
  public DateOnly OpenedOn { get; }

  public IReadOnlyList<Repayment> Repayments => _repayments.AsReadOnly();

  public Money Outstanding =>
    Money.Create(Amount.Value - _repayments.Sum(repayment => repayment.Amount.Value), Amount.Currency);

  public bool IsSettled => Outstanding.Value == 0;

  private Loan(
    Guid id, Guid userId, Guid walletId, LoanDirection direction, string contact, Money amount, DateOnly openedOn)
  {
    Id = id;
    UserId = userId;
    WalletId = walletId;
    Direction = direction;
    Contact = contact;
    Amount = amount;
    OpenedOn = openedOn;
  }

  public static Loan Open(
    Guid? id,
    Guid userId,
    Guid walletId,
    LoanDirection direction,
    string contact,
    Money amount,
    DateOnly openedOn)
  {
    Guard.Against.NullOrWhiteSpace(contact);

    if (amount.Value <= 0)
    {
      throw new ArgumentOutOfRangeException(nameof(amount), amount.Value, "amount.must.be.greater.than.zero");
    }

    return new Loan(id ?? Guid.NewGuid(), userId, walletId, direction, contact.Trim(), amount, openedOn);
  }

  public Repayment AddRepayment(Money amount, DateOnly date, Guid walletId)
  {
    if (amount.Value <= 0)
    {
      throw new ArgumentOutOfRangeException(nameof(amount), amount.Value, "amount.must.be.greater.than.zero");
    }

    if (amount.Value > Outstanding.Value)
    {
      throw new InvalidOperationException("repayment.exceeds.outstanding");
    }

    var repayment = new Repayment(Guid.NewGuid(), amount, date, walletId);
    _repayments.Add(repayment);
    return repayment;
  }
}
