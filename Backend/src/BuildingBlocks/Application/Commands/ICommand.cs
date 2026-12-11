namespace Service.Kanban.Study.BuildingBlocks.Application.Commands;

public interface ICommand
{
    Guid Id { get; }
}

public interface ICommand<out TResult>
{
    Guid Id { get; }
}
