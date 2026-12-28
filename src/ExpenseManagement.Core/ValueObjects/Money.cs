namespace ExpenseManagement.Core.ValueObjects;

/// <summary>
/// A monetary value: an amount in a <see cref="Currency"/>. Sign-neutral (may be negative or
/// zero) so it can also express a wallet balance. Limited to <see cref="MaxDecimalPlaces"/>.
/// The "greater than zero" rule is contextual and stays on the entry (e.g. Expense), not here.
/// </summary>
public class Money : ValueObject
{
  public const int MaxDecimalPlaces = 2;

  public decimal Value { get; }
  public Currency Currency { get; }

  private Money(decimal value, Currency currency)
  {
    Value = value;
    Currency = currency;
  }

  public static Money Create(decimal value, Currency? currency = null)
  {
    if (decimal.Round(value, MaxDecimalPlaces) != value)
    {
      throw new ArgumentException($"money.max.{MaxDecimalPlaces}.decimals", nameof(value));
    }

    return new Money(value, currency ?? Currency.Default);
  }

  protected override IEnumerable<object> GetEqualityComponents()
  {
    yield return Value;
    yield return Currency;
  }

  public override string ToString() => $"{Value} {Currency.Code}";
}
