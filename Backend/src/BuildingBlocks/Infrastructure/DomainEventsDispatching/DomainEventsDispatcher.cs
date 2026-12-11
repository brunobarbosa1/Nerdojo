using Service.Kanban.Study.BuildingBlocks.Application.Events;
using Service.Kanban.Study.BuildingBlocks.Domain;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Processing;
using Microsoft.Extensions.DependencyInjection;

namespace Service.Kanban.Study.BuildingBlocks.Infrastructure.DomainEventsDispatching;

/// Runs inside the unit of work, before SaveChanges (ADR 0021): in-process IDomainEventHandler&lt;T&gt; handlers
/// run in the same transaction.
/// Handlers may raise new events; dispatching repeats until no events remain.
internal sealed class DomainEventsDispatcher(
    IDomainEventsAccessor domainEventsAccessor,
    IServiceProvider serviceProvider) : IDomainEventsDispatcher
{
    private const int MaxDispatchRounds = 10;

    public async Task DispatchEventsAsync(CancellationToken cancellationToken)
    {
        for (var round = 0; round < MaxDispatchRounds; round++)
        {
            var domainEvents = domainEventsAccessor.GetAllDomainEvents();
            if (domainEvents.Count == 0)
            {
                return;
            }

            domainEventsAccessor.ClearAllDomainEvents();

            foreach (var domainEvent in domainEvents)
            {
                await PublishToDomainEventHandlersAsync(domainEvent, cancellationToken);
            }
        }

        throw new InvalidOperationException(
            $"Domain events were still being raised after {MaxDispatchRounds} rounds. Check for cyclic domain event handlers.");
    }

    private async Task PublishToDomainEventHandlersAsync(IDomainEvent domainEvent, CancellationToken cancellationToken)
    {
        var handlerInterface = typeof(IDomainEventHandler<>).MakeGenericType(domainEvent.GetType());

        foreach (var handler in serviceProvider.GetServices(handlerInterface).OfType<object>())
        {
            await HandlerInvoker.InvokeAsync(handlerInterface, handler, domainEvent, cancellationToken);
        }
    }
}
