namespace Service.Kanban.Study.BuildingBlocks.Application.Events;

/// Handles a notification read from the outbox, outside the original transaction.
/// Allowed side effects: publish an integration event or enqueue an internal command.
/// Never change aggregates here: schedule an internal command instead.
/// Implementations are internal sealed classes named "...NotificationHandler".
public interface INotificationHandler<in TNotification>
    where TNotification : IDomainEventNotification
{
    Task Handle(TNotification notification, CancellationToken cancellationToken);
}
