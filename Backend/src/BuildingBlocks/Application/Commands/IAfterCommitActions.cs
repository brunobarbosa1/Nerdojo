namespace Service.Kanban.Study.BuildingBlocks.Application.Commands;

public interface IAfterCommitActions
{
    void Add(Action action);
}
