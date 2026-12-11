using System.Reflection;
using Service.Kanban.Study.BuildingBlocks.Application.IntegrationEvents;
using Microsoft.Extensions.DependencyInjection;

namespace Service.Kanban.Study.BuildingBlocks.Infrastructure.Inbox;

/// Subscribes a module to the integration events it declared. The bus callback only writes to the inbox.
public static class IntegrationEventsSubscriber
{
    private static readonly MethodInfo SubscribeMethod =
        typeof(IntegrationEventsSubscriber).GetMethod(nameof(Subscribe), BindingFlags.NonPublic | BindingFlags.Static)
        ?? throw new InvalidOperationException("Subscribe method not found.");

    public static void SubscribeAll(
        IServiceProvider moduleServiceProvider,
        IEventsBus eventsBus,
        IEnumerable<Type> subscribedIntegrationEvents)
    {
        foreach (var integrationEventType in subscribedIntegrationEvents)
        {
            SubscribeMethod
                .MakeGenericMethod(integrationEventType)
                .Invoke(null, [moduleServiceProvider, eventsBus]);
        }
    }

    private static void Subscribe<TIntegrationEvent>(IServiceProvider moduleServiceProvider, IEventsBus eventsBus)
        where TIntegrationEvent : IntegrationEvent
    {
        eventsBus.Subscribe<TIntegrationEvent>(async (integrationEvent, cancellationToken) =>
        {
            await using var scope = moduleServiceProvider.CreateAsyncScope();
            var inboxWriter = scope.ServiceProvider.GetRequiredService<InboxWriter>();
            await inboxWriter.WriteAsync(integrationEvent, cancellationToken);
        });
    }
}
