namespace ExpenseManagement.Core.ContributorAggregate;

// DEPRECATED — reference-only template scaffolding (see Contributor).
[Obsolete("Reference-only template scaffolding; not part of the expense domain. Do not build on it.")]
public class ContributorStatus : SmartEnum<ContributorStatus>
{
  public static readonly ContributorStatus CoreTeam = new(nameof(CoreTeam), 1);
  public static readonly ContributorStatus Community = new(nameof(Community), 2);
  public static readonly ContributorStatus NotSet = new(nameof(NotSet), 3);

  protected ContributorStatus(string name, int value) : base(name, value) { }
}

