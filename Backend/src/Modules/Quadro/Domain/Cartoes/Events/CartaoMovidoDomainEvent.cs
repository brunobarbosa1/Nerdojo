using Service.Kanban.Study.BuildingBlocks.Domain;

namespace Service.Kanban.Study.Modules.Quadro.Domain.Cartoes.Events;

public sealed record CartaoMovidoDomainEvent(CartaoId CartaoId, Coluna ColunaDeOrigem, Coluna ColunaDeDestino) : DomainEventBase;
