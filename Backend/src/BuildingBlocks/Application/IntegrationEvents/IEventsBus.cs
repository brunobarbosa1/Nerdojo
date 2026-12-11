namespace Service.Kanban.Study.BuildingBlocks.Application.IntegrationEvents;

/// Publish/subscribe between modules (ADR 0015). Subscribers only write the event to their inbox;
/// the real handling happens later, in the subscriber module's own transaction.
public interface IEventsBus
{
    Task Publish<TEvent>(TEvent integrationEvent, CancellationToken cancellationToken = default)
        where TEvent : IntegrationEvent;

    void Subscribe<TEvent>(Func<TEvent, CancellationToken, Task> handler)
        where TEvent : IntegrationEvent;
}
