using Service.Kanban.Study.BuildingBlocks.Domain;

namespace Service.Kanban.Study.BuildingBlocks.Infrastructure.DomainEventsDispatching;

internal interface IDomainEventsAccessor
{
    IReadOnlyCollection<IDomainEvent> GetAllDomainEvents();

    void ClearAllDomainEvents();
}
