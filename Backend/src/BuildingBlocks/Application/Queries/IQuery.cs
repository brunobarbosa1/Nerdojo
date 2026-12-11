namespace Service.Kanban.Study.BuildingBlocks.Application.Queries;

/// A request that reads data and never changes state (ADR 0007, 0009).
public interface IQuery<out TResult>
{
}
