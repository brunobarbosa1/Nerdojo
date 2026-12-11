namespace Service.Kanban.Study.BuildingBlocks.Application.Queries;

/// Handles one query with raw SQL over the module's views. Implementations are internal sealed classes named "...QueryHandler".
public interface IQueryHandler<in TQuery, TResult>
    where TQuery : IQuery<TResult>
{
    Task<TResult> Handle(TQuery query, CancellationToken cancellationToken);
}
