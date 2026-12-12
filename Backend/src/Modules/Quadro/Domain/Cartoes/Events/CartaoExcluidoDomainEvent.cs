using Service.Kanban.Study.BuildingBlocks.Domain;

namespace Service.Kanban.Study.Modules.Quadro.Domain.Cartoes.Events;

public sealed record CartaoExcluidoDomainEvent(CartaoId CartaoId) : DomainEventBase;
