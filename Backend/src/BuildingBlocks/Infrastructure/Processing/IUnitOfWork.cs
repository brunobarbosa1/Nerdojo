namespace Service.Kanban.Study.BuildingBlocks.Infrastructure.Processing;

internal interface IUnitOfWork
{
    Task<int> CommitAsync(CancellationToken cancellationToken);
}
