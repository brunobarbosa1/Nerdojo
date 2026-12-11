namespace Service.Kanban.Study.BuildingBlocks.Domain;

/// Base for every entity (aggregate roots included). Holds the domain events raised by the entity
/// and the CheckRule guard used to protect invariants (ADR 0013).
public abstract class Entity
{
    private List<IDomainEvent>? _domainEvents;

    public IReadOnlyCollection<IDomainEvent> DomainEvents =>
        _domainEvents is null ? Array.Empty<IDomainEvent>() : _domainEvents.AsReadOnly();

    public void ClearDomainEvents()
    {
        _domainEvents?.Clear();
    }

    protected static void CheckRule(IBusinessRule rule)
    {
        if (rule.IsBroken())
        {
            throw new BusinessRuleValidationException(rule);
        }
    }

    protected void AddDomainEvent(IDomainEvent domainEvent)
    {
        _domainEvents ??= [];
        _domainEvents.Add(domainEvent);
    }
}
