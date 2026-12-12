using Service.Kanban.Study.BuildingBlocks.Domain;

namespace Service.Kanban.Study.Modules.Quadro.Domain.Tags.Events;

public sealed record TagExcluidaDomainEvent(TagId TagId) : DomainEventBase;
