namespace ExpenseManagement.Core.ContributorAggregate;

// DEPRECATED — reference only.
// The Contributor aggregate comes from the Ardalis Clean Architecture template and is NOT
// part of the expense domain. It is kept as a working end-to-end example (aggregate, spec,
// domain event, EF config, CRUD use cases, tests) to mirror when building the real features.
// Do not build on it; see expense-manager-docs/Domain/Ubiquitous Language.md.
[Obsolete("Reference-only template scaffolding; not part of the expense domain. Do not build on it.")]
public class Contributor(string name) : EntityBase, IAggregateRoot
{
  // Example of validating primary constructor inputs
  // See: https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/tutorials/primary-constructors#initialize-base-class
  public string Name { get; private set; } = Guard.Against.NullOrEmpty(name, nameof(name));
  public ContributorStatus Status { get; private set; } = ContributorStatus.NotSet;
  public PhoneNumber? PhoneNumber { get; private set; }

  public void SetPhoneNumber(string phoneNumber) => PhoneNumber = new PhoneNumber(string.Empty, phoneNumber, string.Empty);

  public void UpdateName(string newName) => Name = Guard.Against.NullOrEmpty(newName, nameof(newName));
}

public class PhoneNumber(string countryCode,
  string number,
  string? extension) : ValueObject
{
  public string CountryCode { get; private set; } = countryCode;
  public string Number { get; private set; } = number;
  public string? Extension { get; private set; } = extension;

  protected override IEnumerable<object> GetEqualityComponents()
  {
    yield return CountryCode;
    yield return Number;
    yield return Extension ?? String.Empty;
  }
}
