using Service.Kanban.Study.BuildingBlocks.Domain;

namespace Service.Kanban.Study.BuildingBlocks.Application.Events;

/// A domain event wrapped for the outbox. Every domain event that must cause something outside
/// the current transaction (publish an integration event, schedule an internal command)
/// gets exactly one notification type in the Application layer (ADR 0021).
public interface IDomainEventNotification
{
    Guid Id { get; }
}

public interface IDomainEventNotification<out TDomainEvent> : IDomainEventNotification
    where TDomainEvent : IDomainEvent
{
    TDomainEvent DomainEvent { get; }
}
