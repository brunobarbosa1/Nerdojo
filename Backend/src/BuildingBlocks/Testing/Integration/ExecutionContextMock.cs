using Service.Kanban.Study.BuildingBlocks.Application;

namespace Service.Kanban.Study.BuildingBlocks.Testing.Integration;

public sealed class ExecutionContextMock(Guid userId) : IExecutionContextAccessor
{
    public Guid UserId { get; private set; } = userId;

    public Guid CorrelationId { get; } = Guid.NewGuid();

    public bool IsAvailable => true;

    public void SetUserId(Guid newUserId)
    {
        UserId = newUserId;
    }
}
