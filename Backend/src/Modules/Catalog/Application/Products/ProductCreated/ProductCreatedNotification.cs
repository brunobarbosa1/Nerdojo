using Service.Kanban.Study.BuildingBlocks.Application.Events;
using Service.Kanban.Study.Modules.Catalog.Domain.Products.Events;

namespace Service.Kanban.Study.Modules.Catalog.Application.Products.ProductCreated;

/// Having this type is what makes ProductCreatedDomainEvent go to the outbox (ADR 0021).
internal sealed record ProductCreatedNotification(ProductCreatedDomainEvent DomainEvent, Guid Id)
    : DomainNotificationBase<ProductCreatedDomainEvent>(DomainEvent, Id);
