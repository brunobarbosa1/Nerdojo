using System.Collections.Concurrent;
using System.Collections.Immutable;
using Service.Kanban.Study.BuildingBlocks.Application.IntegrationEvents;
using Microsoft.Extensions.Logging;

namespace Service.Kanban.Study.BuildingBlocks.Infrastructure.EventBus;

/// In-process publish/subscribe between modules (ADR 0015). One instance per host, shared by all modules.
/// Swap for a broker (RabbitMQ, Azure Service Bus...) by implementing IEventsBus; modules do not change.
public sealed class InMemoryEventsBus(ILogger<InMemoryEventsBus> logger) : IEventsBus
{
    private readonly ConcurrentDictionary<Type, ImmutableList<Func<IntegrationEvent, CancellationToken, Task>>> _handlers = new();

    public async Task Publish<TEvent>(TEvent integrationEvent, CancellationToken cancellationToken = default)
        where TEvent : IntegrationEvent
    {
        var eventType = integrationEvent.GetType();
        logger.LogInformation("Publishing {IntegrationEvent} {IntegrationEventId}", eventType.FullName, integrationEvent.Id);

        if (!_handlers.TryGetValue(eventType, out var handlers))
        {
            return;
        }

        foreach (var handler in handlers)
        {
            await handler(integrationEvent, cancellationToken);
        }
    }

    public void Subscribe<TEvent>(Func<TEvent, CancellationToken, Task> handler)
        where TEvent : IntegrationEvent
    {
        Func<IntegrationEvent, CancellationToken, Task> untypedHandler =
            (integrationEvent, cancellationToken) => handler((TEvent)integrationEvent, cancellationToken);

        _handlers.AddOrUpdate(
            typeof(TEvent),
            _ => ImmutableList.Create(untypedHandler),
            (_, existing) => existing.Add(untypedHandler));
    }
}
