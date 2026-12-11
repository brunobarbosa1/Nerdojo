namespace Service.Kanban.Study.BuildingBlocks.Application.Commands;

/// Handles one command. Implementations are internal sealed classes named "...CommandHandler".
/// Logging, validation and the unit of work are applied by the module's command pipeline, not here.
public interface ICommandHandler<in TCommand>
    where TCommand : ICommand
{
    Task Handle(TCommand command, CancellationToken cancellationToken);
}

public interface ICommandHandler<in TCommand, TResult>
    where TCommand : ICommand<TResult>
{
    Task<TResult> Handle(TCommand command, CancellationToken cancellationToken);
}
