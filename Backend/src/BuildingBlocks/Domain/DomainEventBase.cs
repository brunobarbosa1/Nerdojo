namespace Service.Kanban.Study.BuildingBlocks.Domain;

/// Base for domain events. Concrete events are positional sealed records named "...DomainEvent"
/// (ADR 0022), e.g. <c>public sealed record ProductCreatedDomainEvent(ProductId ProductId) : DomainEventBase;</c>.
public abstract record DomainEventBase : IDomainEvent
{
    public Guid Id { get; init; } = Guid.NewGuid();

    public DateTime OccurredOn { get; init; } = SystemClock.Now;
}
