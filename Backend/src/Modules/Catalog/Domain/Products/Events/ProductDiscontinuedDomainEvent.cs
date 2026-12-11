using Service.Kanban.Study.BuildingBlocks.Domain;

namespace Service.Kanban.Study.Modules.Catalog.Domain.Products.Events;

public sealed record ProductDiscontinuedDomainEvent(ProductId ProductId) : DomainEventBase;
