using ExpenseManagement.Core.ValueObjects;

namespace ExpenseManagement.Core.UserAggregate;

public class Expense
{
    public Guid Id { get; }
    private readonly Guid _userId;
    private readonly Guid _walletId;
    private readonly Money _amount;

    private Expense(Guid id, Guid userId, Guid walletId, Money amount)
    {
        Id = id;
        _userId = userId;
        _walletId = walletId;
        _amount = amount;
    }

    public static Expense CreateExpense(
        Guid? id,
        Guid userId,
        Guid walletId,
        Money amount)
    {
        // Money already guarantees the 2 decimal places; the "greater than zero" rule is
        // specific to an expense, so it stays here.
        if (amount.Value <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(amount),
                amount.Value,
                "amount.must.be.greater.than.zero");
        }

        return new Expense(id ?? Guid.NewGuid(), userId, walletId, amount);
    }

    public override string ToString()
    {
        return $"{Id}: {_amount} (User: {_userId}, Wallet: {_walletId})";
    }
}
