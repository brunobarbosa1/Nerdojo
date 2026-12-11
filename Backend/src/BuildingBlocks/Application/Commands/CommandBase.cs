namespace Service.Kanban.Study.BuildingBlocks.Application.Commands;

/// Base for public commands sent by the API. Concrete commands are positional sealed records:
/// <c>public sealed record DiscontinueProductCommand(Guid ProductId) : CommandBase;</c>.
public abstract record CommandBase : ICommand
{
    public Guid Id { get; init; } = Guid.NewGuid();
}

/// Base for public commands that return a result.
public abstract record CommandBase<TResult> : ICommand<TResult>
{
    public Guid Id { get; init; } = Guid.NewGuid();
}
