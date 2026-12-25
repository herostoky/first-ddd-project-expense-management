namespace ExpenseManagement.UseCases.Contributors.Get;

// DEPRECATED — reference-only template scaffolding (see the Contributor aggregate).
[Obsolete("Reference-only template scaffolding; not part of the expense domain. Do not build on it.")]
public record GetContributorQuery(int ContributorId) : MediatR.IRequest<Result<ContributorDTO>>;
