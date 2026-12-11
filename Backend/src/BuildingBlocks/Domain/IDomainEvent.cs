namespace Service.Kanban.Study.BuildingBlocks.Domain;

public interface IDomainEvent
{
    Guid Id { get; }

    DateTime OccurredOn { get; }
}
