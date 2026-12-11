using Service.Kanban.Study.BuildingBlocks.Domain;

namespace Service.Kanban.Study.BuildingBlocks.Application.Events;

/// Reacts to a domain event inside the same transaction as the command that raised it (ADR 0021).
/// Use only for consistency that must be immediate inside the module; prefer notifications otherwise.
/// Implementations are internal sealed classes named "...DomainEventHandler".
public interface IDomainEventHandler<in TDomainEvent>
    where TDomainEvent : IDomainEvent
{
    Task Handle(TDomainEvent domainEvent, CancellationToken cancellationToken);
}
