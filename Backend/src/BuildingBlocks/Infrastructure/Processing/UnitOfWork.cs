using Service.Kanban.Study.BuildingBlocks.Infrastructure.DomainEventsDispatching;
using Microsoft.EntityFrameworkCore;

namespace Service.Kanban.Study.BuildingBlocks.Infrastructure.Processing;

/// One transaction per command: dispatch domain events to their handlers and save everything at once.
internal sealed class UnitOfWork(DbContext context, IDomainEventsDispatcher domainEventsDispatcher) : IUnitOfWork
{
    public async Task<int> CommitAsync(CancellationToken cancellationToken)
    {
        await domainEventsDispatcher.DispatchEventsAsync(cancellationToken);

        return await context.SaveChangesAsync(cancellationToken);
    }
}
