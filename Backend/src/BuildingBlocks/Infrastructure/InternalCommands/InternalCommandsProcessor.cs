using System.Text.Json;
using Service.Kanban.Study.BuildingBlocks.Application.Commands;
using Service.Kanban.Study.BuildingBlocks.Application.Data;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Modules;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Processing;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Serialization;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Tenancy;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Service.Kanban.Study.BuildingBlocks.Infrastructure.InternalCommands;

/// Executes pending internal commands through the same command pipeline used by the API.
/// On success the pipeline marks the row as processed in the command's own transaction.
internal sealed class InternalCommandsProcessor(
    ISqlConnectionFactory sqlConnectionFactory,
    IServiceScopeFactory serviceScopeFactory,
    ModuleDescriptor module,
    ModuleProcessingOptions options,
    ILogger<InternalCommandsProcessor> logger)
{
    public async Task ProcessAsync(CancellationToken cancellationToken)
    {
        var table = $"{module.Schema}.internal_commands";
        var connection = sqlConnectionFactory.GetOpenConnection();

        await using var processingLock = await ProcessingLock.TryAcquireAsync(connection, table, cancellationToken);
        if (processingLock is null)
        {
            return;
        }

        var commands = await PendingMessages.GetAsync(connection, table, "enqueue_date", options.BatchSize, cancellationToken);

        foreach (var pendingCommand in commands)
        {
            try
            {
                var commandType = module.ApplicationAssembly.GetType(pendingCommand.Type, throwOnError: true)!;
                var command = (ICommand?)JsonSerializer.Deserialize(pendingCommand.Data, commandType, JsonSerialization.Options)
                    ?? throw new InvalidOperationException($"Internal command {pendingCommand.Id} has empty data.");

                using (TenantScope.Begin(pendingCommand.TenantId))
                {
                    await using var scope = serviceScopeFactory.CreateAsyncScope();
                    var pipeline = scope.ServiceProvider.GetRequiredService<CommandProcessingPipeline>();
                    await pipeline.ExecuteAsync(command, cancellationToken);
                }
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                logger.LogError(exception, "Processing internal command {CommandId} ({CommandType}) failed", pendingCommand.Id, pendingCommand.Type);
                await PendingMessages.MarkAsFailedAsync(connection, table, pendingCommand.Id, exception, options.MaxAttempts, cancellationToken);
            }
        }
    }
}
