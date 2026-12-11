using Service.Kanban.Study.BuildingBlocks.Domain;

namespace Service.Kanban.Study.BuildingBlocks.Application.Events;

public interface IDomainEventHandler<in TDomainEvent>
    where TDomainEvent : IDomainEvent
{
    Task Handle(TDomainEvent domainEvent, CancellationToken cancellationToken);
}
