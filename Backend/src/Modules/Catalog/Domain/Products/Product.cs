using Service.Kanban.Study.BuildingBlocks.Domain;
using Service.Kanban.Study.Modules.Catalog.Domain.Products.Events;
using Service.Kanban.Study.Modules.Catalog.Domain.Products.Rules;
using Service.Kanban.Study.Modules.Catalog.Domain.SharedKernel;

namespace Service.Kanban.Study.Modules.Catalog.Domain.Products;

/// Aggregate root. Reference implementation of the class style required by docs/conventions/domain-model.md:
/// sealed, private state in _fields, private constructors, a static factory named in the ubiquitous language,
/// behavior methods that check rules first, then change state, then raise a domain event.
public sealed class Product : Entity, IAggregateRoot
{
    private readonly List<PriceChange> _priceChanges = [];

    private Sku _sku;
    private string _name;
    private Money _price;
    private ProductStatus _status;
    private DateTime _createdAt;

    private Product()
    {
        // Only for EF Core.
    }

    private Product(Sku sku, string name, Money price)
    {
        Id = new ProductId(Guid.NewGuid());
        _sku = sku;
        _name = name;
        _price = price;
        _status = ProductStatus.Active;
        _createdAt = SystemClock.Now;

        AddDomainEvent(new ProductCreatedDomainEvent(Id, sku.Value, name, price.Amount, price.Currency));
    }

    public ProductId Id { get; private set; }

    public static Product Create(Sku sku, string name, Money price, ISkuUniquenessChecker skuUniquenessChecker)
    {
        CheckRule(new ProductNameCannotBeEmptyRule(name));
        CheckRule(new ProductSkuMustBeUniqueRule(skuUniquenessChecker, sku));

        return new Product(sku, name.Trim(), price);
    }

    public void ChangePrice(Money newPrice)
    {
        CheckRule(new DiscontinuedProductCannotBeChangedRule(_status));

        if (newPrice == _price)
        {
            return;
        }

        _priceChanges.Add(PriceChange.Create(_price, newPrice));
        _price = newPrice;

        AddDomainEvent(new ProductPriceChangedDomainEvent(Id, newPrice.Amount, newPrice.Currency));
    }

    public void Discontinue()
    {
        CheckRule(new DiscontinuedProductCannotBeChangedRule(_status));

        _status = ProductStatus.Discontinued;

        AddDomainEvent(new ProductDiscontinuedDomainEvent(Id));
    }
}
