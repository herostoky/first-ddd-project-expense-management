namespace ExpenseManagement.Core.Interfaces;

// DEPRECATED — reference-only template scaffolding (see Contributor).
[Obsolete("Reference-only template scaffolding; not part of the expense domain. Do not build on it.")]
public interface IDeleteContributorService
{
  // This service and method exist to provide a place in which to fire domain events
  // when deleting this aggregate root entity
  public Task<Result> DeleteContributor(int contributorId);
}
