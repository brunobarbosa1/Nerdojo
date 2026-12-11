using Service.Kanban.Study.BuildingBlocks.Domain;

namespace Service.Kanban.Study.BuildingBlocks.Application.Events;

/// Base for notifications. Concrete notifications are internal sealed records named "...Notification":
/// <c>internal sealed record ProductCreatedNotification(ProductCreatedDomainEvent DomainEvent, Guid Id)
///     : DomainNotificationBase&lt;ProductCreatedDomainEvent&gt;(DomainEvent, Id);</c>.
public abstract record DomainNotificationBase<TDomainEvent>(TDomainEvent DomainEvent, Guid Id)
    : IDomainEventNotification<TDomainEvent>
    where TDomainEvent : IDomainEvent;
