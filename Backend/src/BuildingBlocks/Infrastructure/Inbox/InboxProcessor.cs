using System.Text.Json;
using Service.Kanban.Study.BuildingBlocks.Application.Data;
using Service.Kanban.Study.BuildingBlocks.Application.IntegrationEvents;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Modules;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Processing;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Serialization;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Tenancy;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Service.Kanban.Study.BuildingBlocks.Infrastructure.Inbox;

/// Reads pending integration events from the inbox and runs their IIntegrationEventHandler&lt;T&gt; handlers.
internal sealed class InboxProcessor(
    ISqlConnectionFactory sqlConnectionFactory,
    IServiceScopeFactory serviceScopeFactory,
    IntegrationEventsRegistry integrationEventsRegistry,
    ModuleDescriptor module,
    ModuleProcessingOptions options,
    ILogger<InboxProcessor> logger)
{
    public async Task ProcessAsync(CancellationToken cancellationToken)
    {
        if (integrationEventsRegistry.SubscribedTypes.Count == 0)
        {
            return;
        }

        var table = $"{module.Schema}.inbox_messages";
        var connection = sqlConnectionFactory.GetOpenConnection();

        await using var processingLock = await ProcessingLock.TryAcquireAsync(connection, table, cancellationToken);
        if (processingLock is null)
        {
            return;
        }

        var messages = await PendingMessages.GetAsync(connection, table, "occurred_on", options.BatchSize, cancellationToken);

        foreach (var message in messages)
        {
            try
            {
                using (TenantScope.Begin(message.TenantId))
                {
                    await HandleAsync(message, cancellationToken);
                }

                await PendingMessages.MarkAsProcessedAsync(connection, table, message.Id, cancellationToken);
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                logger.LogError(exception, "Processing inbox message {MessageId} ({MessageType}) failed", message.Id, message.Type);
                await PendingMessages.MarkAsFailedAsync(connection, table, message.Id, exception, options.MaxAttempts, cancellationToken);
            }
        }
    }

    private async Task HandleAsync(PendingMessage message, CancellationToken cancellationToken)
    {
        var eventType = integrationEventsRegistry.GetIntegrationEventType(message.Type);
        var integrationEvent = JsonSerializer.Deserialize(message.Data, eventType, JsonSerialization.Options)
            ?? throw new InvalidOperationException($"Inbox message {message.Id} has empty data.");

        var handlerInterface = typeof(IIntegrationEventHandler<>).MakeGenericType(eventType);

        await using var scope = serviceScopeFactory.CreateAsyncScope();
        foreach (var handler in scope.ServiceProvider.GetServices(handlerInterface).OfType<object>())
        {
            await HandlerInvoker.InvokeAsync(handlerInterface, handler, integrationEvent, cancellationToken);
        }
    }
}
