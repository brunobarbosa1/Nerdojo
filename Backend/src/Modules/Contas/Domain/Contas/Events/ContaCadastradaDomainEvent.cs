using Service.Kanban.Study.BuildingBlocks.Domain;

namespace Service.Kanban.Study.Modules.Contas.Domain.Contas.Events;

public sealed record ContaCadastradaDomainEvent(ContaId ContaId) : DomainEventBase;
