using Service.Kanban.Study.BuildingBlocks.Testing.Domain;
using Service.Kanban.Study.Modules.Catalog.Domain.Products;
using Service.Kanban.Study.Modules.Catalog.Domain.Products.Events;
using Service.Kanban.Study.Modules.Catalog.Domain.Products.Rules;
using Service.Kanban.Study.Modules.Catalog.Domain.SharedKernel;
using Service.Kanban.Study.Modules.Catalog.UnitTests.SeedWork;

namespace Service.Kanban.Study.Modules.Catalog.UnitTests.Products;

/// Naming: {Method}_{Scenario}_{ExpectedOutcome}. Arrange / Act / Assert. One behavior per test.
[TestFixture]
public sealed class ProductTests : DomainTestBase
{
    [Test]
    public void Create_WithUniqueSku_PublishesProductCreatedDomainEvent()
    {
        // Act
        var product = ProductFactory.Create(sku: "kb-001", name: "Keyboard");

        // Assert
        var productCreated = AssertPublishedDomainEvent<ProductCreatedDomainEvent>(product);
        Assert.That(productCreated.ProductId, Is.EqualTo(product.Id));
        Assert.That(productCreated.Sku, Is.EqualTo("KB-001"));
        Assert.That(productCreated.Name, Is.EqualTo("Keyboard"));
    }

    [Test]
    public void Create_WithExistingSku_BreaksProductSkuMustBeUniqueRule()
    {
        AssertBrokenRule<ProductSkuMustBeUniqueRule>(() => ProductFactory.Create(skuIsUnique: false));
    }

    [Test]
    public void Create_WithEmptyName_BreaksProductNameCannotBeEmptyRule()
    {
        AssertBrokenRule<ProductNameCannotBeEmptyRule>(() => ProductFactory.Create(name: "  "));
    }

    [Test]
    public void ChangePrice_WithDifferentPrice_PublishesProductPriceChangedDomainEvent()
    {
        // Arrange
        var product = ProductFactory.CreateWithoutDomainEvents(price: 100m);

        // Act
        product.ChangePrice(Money.Of(120m, "BRL"));

        // Assert
        var priceChanged = AssertPublishedDomainEvent<ProductPriceChangedDomainEvent>(product);
        Assert.That(priceChanged.NewPriceAmount, Is.EqualTo(120m));
        Assert.That(priceChanged.NewPriceCurrency, Is.EqualTo("BRL"));
    }

    [Test]
    public void ChangePrice_WithSamePrice_DoesNotPublishProductPriceChangedDomainEvent()
    {
        // Arrange
        var product = ProductFactory.CreateWithoutDomainEvents(price: 100m, currency: "BRL");

        // Act
        product.ChangePrice(Money.Of(100m, "BRL"));

        // Assert
        AssertDomainEventNotPublished<ProductPriceChangedDomainEvent>(product);
    }

    [Test]
    public void ChangePrice_WhenDiscontinued_BreaksDiscontinuedProductCannotBeChangedRule()
    {
        // Arrange
        var product = ProductFactory.CreateWithoutDomainEvents();
        product.Discontinue();

        // Assert
        AssertBrokenRule<DiscontinuedProductCannotBeChangedRule>(() =>
        {
            // Act
            product.ChangePrice(Money.Of(1m, "BRL"));
        });
    }

    [Test]
    public void Discontinue_WhenActive_PublishesProductDiscontinuedDomainEvent()
    {
        // Arrange
        var product = ProductFactory.CreateWithoutDomainEvents();

        // Act
        product.Discontinue();

        // Assert
        var discontinued = AssertPublishedDomainEvent<ProductDiscontinuedDomainEvent>(product);
        Assert.That(discontinued.ProductId, Is.EqualTo(product.Id));
    }

    [Test]
    public void Discontinue_WhenAlreadyDiscontinued_BreaksDiscontinuedProductCannotBeChangedRule()
    {
        // Arrange
        var product = ProductFactory.CreateWithoutDomainEvents();
        product.Discontinue();

        // Assert
        AssertBrokenRule<DiscontinuedProductCannotBeChangedRule>(product.Discontinue);
    }

    [Test]
    public void SkuOf_WithInvalidCharacters_BreaksSkuMustHaveValidFormatRule()
    {
        AssertBrokenRule<SkuMustHaveValidFormatRule>(() => Sku.Of("KB 001!"));
    }
}
