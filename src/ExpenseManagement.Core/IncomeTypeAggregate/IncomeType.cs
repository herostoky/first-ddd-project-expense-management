namespace ExpenseManagement.Core.IncomeTypeAggregate;

/// <summary>
/// A user-owned category for income (e.g. Salary, Other). Uniqueness of the name per user
/// is an application-level rule, enforced in the use case, not here.
/// </summary>
public class IncomeType : IAggregateRoot
{
  public static readonly IReadOnlyList<string> DefaultNames = ["Salary", "Other"];

  public Guid Id { get; }
  public Guid UserId { get; }
  public string Name { get; }

  private IncomeType(Guid id, Guid userId, string name)
  {
    Id = id;
    UserId = userId;
    Name = name;
  }

  public static IncomeType Create(Guid? id, Guid userId, string name)
  {
    Guard.Against.NullOrWhiteSpace(name);
    return new IncomeType(id ?? Guid.NewGuid(), userId, name.Trim());
  }

  public static IEnumerable<IncomeType> CreateDefaultsFor(Guid userId)
    => DefaultNames.Select(name => Create(id: null, userId, name));
}
