namespace Service.Kanban.Study.BuildingBlocks.Infrastructure.Modules;

/// Background processing of outbox, inbox and internal commands.
/// PollingInterval = null disables the background loop (used by integration tests, which run cycles explicitly).
public sealed record ModuleProcessingOptions(TimeSpan? PollingInterval, int BatchSize = 50, int MaxAttempts = 3)
{
    public static ModuleProcessingOptions Default { get; } = new(TimeSpan.FromSeconds(2));

    public static ModuleProcessingOptions Disabled { get; } = new(PollingInterval: null);
}
