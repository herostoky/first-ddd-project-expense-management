namespace ExpenseManagement.Core.ContributorAggregate.Specifications;

// DEPRECATED — reference-only template scaffolding (see Contributor).
[Obsolete("Reference-only template scaffolding; not part of the expense domain. Do not build on it.")]
public class ContributorByIdSpec : Specification<Contributor>
{
  public ContributorByIdSpec(int contributorId) =>
    Query
        .Where(contributor => contributor.Id == contributorId);
}
