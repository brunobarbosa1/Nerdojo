using Service.Kanban.Study.BuildingBlocks.Application.Commands;

namespace Service.Kanban.Study.BuildingBlocks.Infrastructure.Processing;

internal sealed class AfterCommitActions : IAfterCommitActions
{
    private readonly List<Action> _actions = [];

    public void Add(Action action) => _actions.Add(action);

    public void Run() => _actions.ForEach(action => action());
}
