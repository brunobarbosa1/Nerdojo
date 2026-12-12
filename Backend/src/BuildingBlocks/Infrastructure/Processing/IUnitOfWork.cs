namespace Service.Kanban.Study.BuildingBlocks.Infrastructure.Processing;

internal interface IUnitOfWork
{
    Task BeginAsync(CancellationToken cancellationToken);

    Task CommitAsync(CancellationToken cancellationToken);
}
