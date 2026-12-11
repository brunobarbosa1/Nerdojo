using Service.Kanban.Study.BuildingBlocks.Application.IntegrationEvents;

namespace Service.Kanban.Study.Modules.Catalog.IntegrationEvents;

public sealed record ProductCreatedIntegrationEvent(
    Guid Id,
    DateTime OccurredOn,
    Guid ProductId,
    string Sku,
    string Name,
    decimal PriceAmount,
    string PriceCurrency) : IntegrationEvent(Id, OccurredOn);
