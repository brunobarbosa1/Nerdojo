namespace Service.Kanban.Study.BuildingBlocks.Application.Commands;

/// Persists an internal command so it is processed later, in its own transaction.
public interface ICommandsScheduler
{
    Task EnqueueAsync(InternalCommandBase command, CancellationToken cancellationToken = default);
}
