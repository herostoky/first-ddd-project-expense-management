using ExpenseManagement.Core.ValueObjects;

namespace ExpenseManagement.Core.TransferAggregate;

/// <summary>
/// Moving money from one wallet to another, with an optional fee. "Both wallets belong to the
/// same user" cannot be checked here (wallets live in the User aggregate); the use case enforces it.
/// </summary>
public class Transfer : IAggregateRoot
{
  public Guid Id { get; }
  public Guid UserId { get; }
  public Guid FromWalletId { get; }
  public Guid ToWalletId { get; }
  public Money Amount { get; }
  public Money? Fee { get; }
  public DateOnly OccurredOn { get; }

  private Transfer(
    Guid id, Guid userId, Guid fromWalletId, Guid toWalletId, Money amount, Money? fee, DateOnly occurredOn)
  {
    Id = id;
    UserId = userId;
    FromWalletId = fromWalletId;
    ToWalletId = toWalletId;
    Amount = amount;
    Fee = fee;
    OccurredOn = occurredOn;
  }

  public static Transfer Create(
    Guid? id,
    Guid userId,
    Guid fromWalletId,
    Guid toWalletId,
    Money amount,
    Money? fee,
    DateOnly occurredOn)
  {
    if (fromWalletId == toWalletId)
    {
      throw new ArgumentException("transfer.wallets.must.differ", nameof(toWalletId));
    }

    if (amount.Value <= 0)
    {
      throw new ArgumentOutOfRangeException(nameof(amount), amount.Value, "amount.must.be.greater.than.zero");
    }

    if (fee is not null && fee.Value < 0)
    {
      throw new ArgumentOutOfRangeException(nameof(fee), fee.Value, "fee.must.not.be.negative");
    }

    return new Transfer(id ?? Guid.NewGuid(), userId, fromWalletId, toWalletId, amount, fee, occurredOn);
  }
}
