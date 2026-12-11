using Service.Kanban.Study.BuildingBlocks.Testing.Domain;
using Service.Kanban.Study.Modules.Catalog.Domain.Products;
using Service.Kanban.Study.Modules.Catalog.Domain.SharedKernel;

namespace Service.Kanban.Study.Modules.Catalog.UnitTests.SeedWork;

/// SUT factory (Mark Seemann): builds aggregates through the public domain API only,
/// so the aggregate is in exactly the state production code would put it.
internal static class ProductFactory
{
    public static Product Create(
        string sku = "KB-001",
        string name = "Keyboard",
        decimal price = 100m,
        string currency = "BRL",
        bool skuIsUnique = true)
    {
        var skuUniquenessChecker = Substitute.For<ISkuUniquenessChecker>();
        skuUniquenessChecker.IsUnique(Arg.Any<Sku>()).Returns(skuIsUnique);

        return Product.Create(Sku.Of(sku), name, Money.Of(price, currency), skuUniquenessChecker);
    }

    public static Product CreateWithoutDomainEvents(decimal price = 100m, string currency = "BRL")
    {
        var product = Create(price: price, currency: currency);
        DomainEventsTestHelper.ClearAllDomainEvents(product);
        return product;
    }
}
