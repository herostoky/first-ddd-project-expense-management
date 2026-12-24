namespace ExpenseManagement.Core.ContributorAggregate.Events;

/// <summary>
/// A domain event that is dispatched whenever a contributor is deleted.
/// The DeleteContributorService is used to dispatch this event.
/// </summary>
// DEPRECATED — reference-only template scaffolding (see Contributor).
[Obsolete("Reference-only template scaffolding; not part of the expense domain. Do not build on it.")]
internal sealed class ContributorDeletedEvent(int contributorId) : DomainEventBase
{
  public int ContributorId { get; init; } = contributorId;
}
