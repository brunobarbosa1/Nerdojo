using Microsoft.EntityFrameworkCore;

namespace Service.Kanban.Study.BuildingBlocks.Infrastructure.Outbox;

/// Adds outbox rows to the module DbContext, so they are saved in the same transaction as the aggregates.
internal sealed class OutboxAccessor(DbContext dbContext) : IOutbox
{
    public void Add(OutboxMessage message)
    {
        dbContext.Set<OutboxMessage>().Add(message);
    }
}
