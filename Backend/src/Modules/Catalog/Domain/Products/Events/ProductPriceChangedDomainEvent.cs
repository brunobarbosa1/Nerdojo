using Service.Kanban.Study.BuildingBlocks.Domain;

namespace Service.Kanban.Study.Modules.Catalog.Domain.Products.Events;

public sealed record ProductPriceChangedDomainEvent(
    ProductId ProductId,
    decimal NewPriceAmount,
    string NewPriceCurrency) : DomainEventBase;
