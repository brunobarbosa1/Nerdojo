using Service.Kanban.Study.BuildingBlocks.Domain;

namespace Service.Kanban.Study.Modules.Quadro.Domain.Cartoes.Events;

public sealed record CartaoCriadoDomainEvent(CartaoId CartaoId, Coluna Coluna) : DomainEventBase;
