using ExpenseManagement.Core.ValueObjects;

namespace ExpenseManagement.UnitTests.Core.ValueObjects;

public class MoneyTests
{
  [Fact]
  public void Create_UsesDefaultCurrency_WhenNoneGiven()
  {
    var money = Money.Create(10.50m);

    money.Value.Should().Be(10.50m);
    money.Currency.Should().Be(Currency.Default);
  }

  [Fact]
  public void Create_WhenMoreThanTwoDecimals_ShouldThrow()
  {
    Action act = static () => Money.Create(1.234m);

    act.Should().Throw<ArgumentException>();
  }

  [Fact]
  public void Create_AllowsNegativeAndZero()
  {
    Money.Create(0m).Value.Should().Be(0m);
    Money.Create(-3.00m).Value.Should().Be(-3.00m);
  }

  [Fact]
  public void Equality_IsByValueAndCurrency()
  {
    Money.Create(10m).Should().Be(Money.Create(10m));
    Money.Create(10m).Should().NotBe(Money.Create(11m));
    Money.Create(10m, Currency.Create("USD"))
      .Should().NotBe(Money.Create(10m, Currency.Create("EUR")));
  }
}
