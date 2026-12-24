namespace ExpenseManagement.UseCases.Contributors.List;

/// <summary>
/// Represents a service that will actually fetch the necessary data
/// Typically implemented in Infrastructure
/// </summary>
// DEPRECATED — reference-only template scaffolding (see the Contributor aggregate).
[Obsolete("Reference-only template scaffolding; not part of the expense domain. Do not build on it.")]
public interface IListContributorsQueryService
{
  Task<IEnumerable<ContributorDTO>> ListAsync();
}
