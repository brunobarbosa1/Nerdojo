using Service.Kanban.Study.BuildingBlocks.Application.Events;
using Service.Kanban.Study.Modules.Catalog.Domain.Products.Events;

namespace Service.Kanban.Study.Modules.Catalog.Application.Products.ProductDiscontinued;

internal sealed record ProductDiscontinuedNotification(ProductDiscontinuedDomainEvent DomainEvent, Guid Id)
    : DomainNotificationBase<ProductDiscontinuedDomainEvent>(DomainEvent, Id);
