using Service.Kanban.Study.BuildingBlocks.Application.IntegrationEvents;

namespace Service.Kanban.Study.BuildingBlocks.Testing.Integration;

/// Records published integration events instead of delivering them. Use in single-module integration tests.
public sealed class EventsBusMock : IEventsBus
{
    private readonly List<IntegrationEvent> _publishedEvents = [];

    public IReadOnlyList<IntegrationEvent> PublishedEvents => _publishedEvents;

    public Task Publish<TEvent>(TEvent integrationEvent, CancellationToken cancellationToken = default)
        where TEvent : IntegrationEvent
    {
        _publishedEvents.Add(integrationEvent);
        return Task.CompletedTask;
    }

    public void Subscribe<TEvent>(Func<TEvent, CancellationToken, Task> handler)
        where TEvent : IntegrationEvent
    {
    }

    public TEvent GetLastPublished<TEvent>()
        where TEvent : IntegrationEvent =>
        _publishedEvents.OfType<TEvent>().LastOrDefault()
            ?? throw new InvalidOperationException($"{typeof(TEvent).Name} was not published.");
}
