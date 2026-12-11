using Service.Kanban.Study.BuildingBlocks.Infrastructure.DomainEventsDispatching;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.InternalCommands;
using Microsoft.EntityFrameworkCore;

namespace Service.Kanban.Study.BuildingBlocks.Infrastructure.Processing;

/// One transaction per command: dispatch domain events (handlers + outbox) and save everything at once.
internal sealed class UnitOfWork(DbContext context, IDomainEventsDispatcher domainEventsDispatcher) : IUnitOfWork
{
    public async Task<int> CommitAsync(CancellationToken cancellationToken)
    {
        await domainEventsDispatcher.DispatchEventsAsync(cancellationToken);

        return await context.SaveChangesAsync(cancellationToken);
    }

    public async Task MarkInternalCommandAsProcessedAsync(Guid internalCommandId, CancellationToken cancellationToken)
    {
        var internalCommand = await context.Set<InternalCommand>()
            .FirstOrDefaultAsync(command => command.Id == internalCommandId, cancellationToken);

        internalCommand?.MarkAsProcessed(DateTime.UtcNow);
    }
}
