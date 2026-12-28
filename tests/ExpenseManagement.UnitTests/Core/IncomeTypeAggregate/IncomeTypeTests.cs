using ExpenseManagement.Core.IncomeTypeAggregate;

namespace ExpenseManagement.UnitTests.Core.IncomeTypeAggregate;

public class IncomeTypeTests
{
  [Fact]
  public void Create_WithBlankName_ShouldFail()
  {
    Action act = () => IncomeType.Create(id: null, userId: Guid.NewGuid(), name: " ");

    act.Should().Throw<ArgumentException>();
  }

  [Fact]
  public void CreateDefaultsFor_ReturnsTheDefaultIncomeTypes()
  {
    var userId = Guid.NewGuid();

    var defaults = IncomeType.CreateDefaultsFor(userId).ToList();

    defaults.Select(t => t.Name).Should().Equal("Salary", "Other");
    defaults.Should().OnlyContain(t => t.UserId == userId);
  }
}
