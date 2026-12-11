using Service.Kanban.Study.BuildingBlocks.Application.IntegrationEvents;

namespace Service.Kanban.Study.Modules.Catalog.IntegrationEvents;

public sealed record ProductDiscontinuedIntegrationEvent(
    Guid Id,
    DateTime OccurredOn,
    Guid ProductId) : IntegrationEvent(Id, OccurredOn);
