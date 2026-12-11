using Service.Kanban.Study.BuildingBlocks.Domain;

namespace Service.Kanban.Study.Modules.Catalog.Domain.Products.Events;

public sealed record ProductCreatedDomainEvent(
    ProductId ProductId,
    string Sku,
    string Name,
    decimal PriceAmount,
    string PriceCurrency) : DomainEventBase;
