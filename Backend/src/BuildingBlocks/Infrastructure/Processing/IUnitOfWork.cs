namespace Service.Kanban.Study.BuildingBlocks.Infrastructure.Processing;

internal interface IUnitOfWork
{
    Task<int> CommitAsync(CancellationToken cancellationToken);

    Task MarkInternalCommandAsProcessedAsync(Guid internalCommandId, CancellationToken cancellationToken);
}
