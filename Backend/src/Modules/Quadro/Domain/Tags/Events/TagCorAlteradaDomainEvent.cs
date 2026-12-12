using Service.Kanban.Study.BuildingBlocks.Domain;

namespace Service.Kanban.Study.Modules.Quadro.Domain.Tags.Events;

public sealed record TagCorAlteradaDomainEvent(TagId TagId, string Cor) : DomainEventBase;
