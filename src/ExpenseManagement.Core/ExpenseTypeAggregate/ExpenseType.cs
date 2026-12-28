namespace ExpenseManagement.Core.ExpenseTypeAggregate;

/// <summary>
/// A user-owned category for expenses (e.g. Food, Shopping, Other). Uniqueness of the name
/// per user is an application-level rule, enforced in the use case, not here.
/// </summary>
public class ExpenseType : IAggregateRoot
{
  public static readonly IReadOnlyList<string> DefaultNames = ["Food", "Shopping", "Other"];

  public Guid Id { get; }
  public Guid UserId { get; }
  public string Name { get; }

  private ExpenseType(Guid id, Guid userId, string name)
  {
    Id = id;
    UserId = userId;
    Name = name;
  }

  public static ExpenseType Create(Guid? id, Guid userId, string name)
  {
    Guard.Against.NullOrWhiteSpace(name);
    return new ExpenseType(id ?? Guid.NewGuid(), userId, name.Trim());
  }

  public static IEnumerable<ExpenseType> CreateDefaultsFor(Guid userId)
    => DefaultNames.Select(name => Create(id: null, userId, name));
}
