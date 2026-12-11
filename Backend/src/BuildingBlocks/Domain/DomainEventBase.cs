namespace Service.Kanban.Study.BuildingBlocks.Domain;

public abstract record DomainEventBase : IDomainEvent
{
    public Guid Id { get; init; } = Guid.NewGuid();

    public DateTime OccurredOn { get; init; } = SystemClock.Now;
}
