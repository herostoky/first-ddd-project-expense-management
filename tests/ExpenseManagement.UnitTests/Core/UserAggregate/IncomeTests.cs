using ExpenseManagement.Core.UserAggregate;
using ExpenseManagement.Core.ValueObjects;

namespace ExpenseManagement.UnitTests.Core.UserAggregate;

public class IncomeTests
{
    [Fact]
    public void Income_WhenIncomeTypeIsMissing_ShouldFail()
    {
        Action act = () => new Income(
            userId: Guid.NewGuid(),
            walletId: Guid.NewGuid(),
            incomeTypeId: Guid.Empty,
            amount: Money.Create(10m),
            date: DateTime.UtcNow,
            description: "test");

        act.Should().Throw<ArgumentException>();
    }
}
