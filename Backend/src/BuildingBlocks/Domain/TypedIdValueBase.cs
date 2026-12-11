namespace Service.Kanban.Study.BuildingBlocks.Domain;

/// Base for strongly typed identifiers (avoids primitive obsession).
/// Concrete ids: <c>public sealed record ProductId : TypedIdValueBase { public ProductId(Guid value) : base(value) { } }</c>.
public abstract record TypedIdValueBase
{
    protected TypedIdValueBase(Guid value)
    {
        if (value == Guid.Empty)
        {
            throw new InvalidOperationException("Id value cannot be empty.");
        }

        Value = value;
    }

    public Guid Value { get; }

    public sealed override string ToString() => Value.ToString();
}
