namespace Service.Kanban.Study.BuildingBlocks.Application.Commands;

/// A request that changes state and returns nothing (ADR 0007).
public interface ICommand
{
    Guid Id { get; }
}

/// A request that changes state and returns a result, typically the id of a created aggregate (ADR 0008).
public interface ICommand<out TResult>
{
    Guid Id { get; }
}
