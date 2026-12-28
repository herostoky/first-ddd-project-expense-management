using ExpenseManagement.Core.ExpenseTypeAggregate;

namespace ExpenseManagement.UnitTests.Core.ExpenseTypeAggregate;

public class ExpenseTypeTests
{
  [Fact]
  public void Create_WithBlankName_ShouldFail()
  {
    Action act = () => ExpenseType.Create(id: null, userId: Guid.NewGuid(), name: " ");

    act.Should().Throw<ArgumentException>();
  }

  [Fact]
  public void Create_SetsNameAndUser()
  {
    var userId = Guid.NewGuid();

    var type = ExpenseType.Create(id: null, userId: userId, name: "Food");

    type.Name.Should().Be("Food");
    type.UserId.Should().Be(userId);
  }

  [Fact]
  public void CreateDefaultsFor_ReturnsTheDefaultExpenseTypes()
  {
    var userId = Guid.NewGuid();

    var defaults = ExpenseType.CreateDefaultsFor(userId).ToList();

    defaults.Select(t => t.Name).Should().Equal("Food", "Shopping", "Other");
    defaults.Should().OnlyContain(t => t.UserId == userId);
  }
}
