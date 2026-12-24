namespace ExpenseManagement.UseCases.Contributors.List;

// DEPRECATED — reference-only template scaffolding (see the Contributor aggregate).
[Obsolete("Reference-only template scaffolding; not part of the expense domain. Do not build on it.")]
public record ListContributorsQuery(int? Skip, int? Take) : IQuery<Result<IEnumerable<ContributorDTO>>>;
