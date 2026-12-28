namespace ExpenseManagement.Core.ValueObjects;

/// <summary>
/// The unit a <see cref="Money"/> value is expressed in. Single currency for v1,
/// modelled as a value object so more can be added later.
/// </summary>
public class Currency : ValueObject
{
  public string Code { get; }

  private Currency(string code) => Code = code;

  public static Currency Create(string code)
  {
    Guard.Against.NullOrWhiteSpace(code);
    return new Currency(code.Trim().ToUpperInvariant());
  }

  // v1 is single currency. Change this to the currency you track in.
  public static readonly Currency Default = new("MUR");

  protected override IEnumerable<object> GetEqualityComponents()
  {
    yield return Code;
  }
}
