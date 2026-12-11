using Service.Kanban.Study.BuildingBlocks.Domain;
using Microsoft.EntityFrameworkCore;

namespace Service.Kanban.Study.BuildingBlocks.Infrastructure.DomainEventsDispatching;

/// Collects domain events from every entity tracked by the module's DbContext (child entities included).
internal sealed class DomainEventsAccessor(DbContext dbContext) : IDomainEventsAccessor
{
    public IReadOnlyCollection<IDomainEvent> GetAllDomainEvents() =>
        dbContext.ChangeTracker
            .Entries<Entity>()
            .SelectMany(entry => entry.Entity.DomainEvents)
            .ToList();

    public void ClearAllDomainEvents()
    {
        foreach (var entry in dbContext.ChangeTracker.Entries<Entity>())
        {
            entry.Entity.ClearDomainEvents();
        }
    }
}
