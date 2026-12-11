using System.Text.Json;
using Service.Kanban.Study.BuildingBlocks.Application.Data;
using Service.Kanban.Study.BuildingBlocks.Application.Events;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.DomainEventsDispatching;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Modules;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Processing;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Serialization;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Tenancy;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Service.Kanban.Study.BuildingBlocks.Infrastructure.Outbox;

/// Reads pending notifications from the outbox and runs their INotificationHandler&lt;T&gt; handlers,
/// each message in its own DI scope. At-least-once: handlers must tolerate duplicates (ADR 0020).
internal sealed class OutboxProcessor(
    ISqlConnectionFactory sqlConnectionFactory,
    IServiceScopeFactory serviceScopeFactory,
    DomainNotificationsRegistry notificationsRegistry,
    ModuleDescriptor module,
    ModuleProcessingOptions options,
    ILogger<OutboxProcessor> logger)
{
    public async Task ProcessAsync(CancellationToken cancellationToken)
    {
        var table = $"{module.Schema}.outbox_messages";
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
                logger.LogError(exception, "Processing outbox message {MessageId} ({MessageType}) failed", message.Id, message.Type);
                await PendingMessages.MarkAsFailedAsync(connection, table, message.Id, exception, options.MaxAttempts, cancellationToken);
            }
        }
    }

    private async Task HandleAsync(PendingMessage message, CancellationToken cancellationToken)
    {
        var notificationType = notificationsRegistry.GetNotificationType(message.Type);
        var notification = JsonSerializer.Deserialize(message.Data, notificationType, JsonSerialization.Options)
            ?? throw new InvalidOperationException($"Outbox message {message.Id} has empty data.");

        var handlerInterface = typeof(INotificationHandler<>).MakeGenericType(notificationType);

        await using var scope = serviceScopeFactory.CreateAsyncScope();
        foreach (var handler in scope.ServiceProvider.GetServices(handlerInterface).OfType<object>())
        {
            await HandlerInvoker.InvokeAsync(handlerInterface, handler, notification, cancellationToken);
        }
    }
}
