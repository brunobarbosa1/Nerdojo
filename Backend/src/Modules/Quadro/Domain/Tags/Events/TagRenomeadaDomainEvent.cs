using Service.Kanban.Study.BuildingBlocks.Domain;

namespace Service.Kanban.Study.Modules.Quadro.Domain.Tags.Events;

public sealed record TagRenomeadaDomainEvent(TagId TagId, string Nome) : DomainEventBase;
