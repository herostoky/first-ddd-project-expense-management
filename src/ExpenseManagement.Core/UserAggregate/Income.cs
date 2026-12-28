using ExpenseManagement.Core.ValueObjects;

namespace ExpenseManagement.Core.UserAggregate;

public class Income
{
  private readonly Guid _userId;
  private readonly Guid _walletId;
  private readonly Guid _incomeTypeId;
  private readonly Money _amount;
  private readonly DateTime _date;
  private readonly string _description;

  public Income(Guid userId, Guid walletId, Guid incomeTypeId, Money amount, DateTime date, string description)
  {
    // An income must be categorised.
    Guard.Against.Default(incomeTypeId);

    _userId = userId;
    _walletId = walletId;
    _incomeTypeId = incomeTypeId;
    _amount = amount;
    _date = date;
    _description = description;
  }
}
