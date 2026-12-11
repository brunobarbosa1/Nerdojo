using Service.Kanban.Study.BuildingBlocks.Infrastructure.Inbox;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.InternalCommands;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Outbox;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Tenancy;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Service.Kanban.Study.BuildingBlocks.Infrastructure.Modules;

/// Polls outbox → inbox → internal commands on a PeriodicTimer (replaces Quartz.NET, ADR 0024).
/// Order matters: an outbox notification may schedule an internal command, processed in the same cycle.
public sealed class ModuleBackgroundProcessing : IAsyncDisposable
{
    private readonly CancellationTokenSource _cancellation = new();
    private readonly Task _loop;

    private ModuleBackgroundProcessing(IServiceProvider moduleServiceProvider, TimeSpan pollingInterval, ILogger logger)
    {
        _loop = Task.Run(() => RunAsync(moduleServiceProvider, pollingInterval, logger, _cancellation.Token));
    }

    public static ModuleBackgroundProcessing? Start(
        IServiceProvider moduleServiceProvider,
        ModuleProcessingOptions options,
        ILogger logger)
    {
        return options.PollingInterval is { } pollingInterval
            ? new ModuleBackgroundProcessing(moduleServiceProvider, pollingInterval, logger)
            : null;
    }

    /// Runs one full processing cycle. Public so integration tests can drive processing deterministically.
    /// Starts without a tenant: each processor restores the tenant of every message it handles (ADR 0033).
    public static async Task RunCycleAsync(IServiceProvider moduleServiceProvider, CancellationToken cancellationToken)
    {
        using var noTenant = TenantScope.Begin(null);
        await using var scope = moduleServiceProvider.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<OutboxProcessor>().ProcessAsync(cancellationToken);
        await scope.ServiceProvider.GetRequiredService<InboxProcessor>().ProcessAsync(cancellationToken);
        await scope.ServiceProvider.GetRequiredService<InternalCommandsProcessor>().ProcessAsync(cancellationToken);
    }

    public async ValueTask DisposeAsync()
    {
        await _cancellation.CancelAsync();
        try
        {
            await _loop;
        }
        catch (OperationCanceledException)
        {
            // Expected on shutdown.
        }

        _cancellation.Dispose();
    }

    private static async Task RunAsync(
        IServiceProvider moduleServiceProvider,
        TimeSpan pollingInterval,
        ILogger logger,
        CancellationToken cancellationToken)
    {
        using var timer = new PeriodicTimer(pollingInterval);
        while (await timer.WaitForNextTickAsync(cancellationToken))
        {
            try
            {
                await RunCycleAsync(moduleServiceProvider, cancellationToken);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                return;
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Background processing cycle failed");
            }
        }
    }
}
