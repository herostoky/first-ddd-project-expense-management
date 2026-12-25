namespace ExpenseManagement.UseCases.Contributors.Update;

// DEPRECATED — reference-only template scaffolding (see the Contributor aggregate).
[Obsolete("Reference-only template scaffolding; not part of the expense domain. Do not build on it.")]
public record UpdateContributorCommand(int ContributorId, string NewName) : MediatR.IRequest<Result<ContributorDTO>>;
