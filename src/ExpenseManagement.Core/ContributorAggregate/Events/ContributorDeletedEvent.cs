namespace ExpenseManagement.Core.ContributorAggregate.Events;

/// <summary>
/// A domain event that is dispatched whenever a contributor is deleted.
/// The DeleteContributorService is used to dispatch this event.
/// </summary>
// DEPRECATED — reference-only template scaffolding (see Contributor).
// Ardalis.SharedKernel 4.0+ decoupled DomainEventBase from MediatR, so the event must now
// opt into MediatR.INotification explicitly to be handled by INotificationHandler<>.
[Obsolete("Reference-only template scaffolding; not part of the expense domain. Do not build on it.")]
internal sealed class ContributorDeletedEvent(int contributorId) : DomainEventBase, INotification
{
  public int ContributorId { get; init; } = contributorId;
}
