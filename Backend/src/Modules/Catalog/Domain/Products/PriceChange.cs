using Service.Kanban.Study.BuildingBlocks.Domain;
using Service.Kanban.Study.Modules.Catalog.Domain.SharedKernel;

namespace Service.Kanban.Study.Modules.Catalog.Domain.Products;

/// Child entity of Product (not an aggregate root): no public members, created only by Product.
public sealed class PriceChange : Entity
{
    private Money _oldPrice;
    private Money _newPrice;
    private DateTime _changedAt;

    private PriceChange()
    {
        // Only for EF Core.
    }

    private PriceChange(Money oldPrice, Money newPrice)
    {
        Id = new PriceChangeId(Guid.NewGuid());
        _oldPrice = oldPrice;
        _newPrice = newPrice;
        _changedAt = SystemClock.Now;
    }

    internal PriceChangeId Id { get; private set; }

    internal static PriceChange Create(Money oldPrice, Money newPrice) => new(oldPrice, newPrice);
}
