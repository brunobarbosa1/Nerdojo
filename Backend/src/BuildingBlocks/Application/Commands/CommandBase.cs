namespace Service.Kanban.Study.BuildingBlocks.Application.Commands;

public abstract record CommandBase : ICommand
{
    public Guid Id { get; init; } = Guid.NewGuid();
}

public abstract record CommandBase<TResult> : ICommand<TResult>
{
    public Guid Id { get; init; } = Guid.NewGuid();
}
