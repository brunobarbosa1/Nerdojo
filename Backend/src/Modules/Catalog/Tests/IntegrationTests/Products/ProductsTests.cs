using Service.Kanban.Study.BuildingBlocks.Application.Emails;
using Service.Kanban.Study.BuildingBlocks.Application.Exceptions;
using Service.Kanban.Study.BuildingBlocks.Application.Validation;
using Service.Kanban.Study.BuildingBlocks.Testing.Integration;
using Service.Kanban.Study.Modules.Catalog.Application.Products.ChangeProductPrice;
using Service.Kanban.Study.Modules.Catalog.Application.Products.CreateProduct;
using Service.Kanban.Study.Modules.Catalog.Application.Products.DiscontinueProduct;
using Service.Kanban.Study.Modules.Catalog.Application.Products.GetProductDetails;
using Service.Kanban.Study.Modules.Catalog.Domain.Products.Rules;
using Service.Kanban.Study.Modules.Catalog.IntegrationEvents;
using Service.Kanban.Study.Modules.Catalog.IntegrationTests.SeedWork;

namespace Service.Kanban.Study.Modules.Catalog.IntegrationTests.Products;

/// One use case per test, executed through the module facade exactly as the API does.
[TestFixture]
public sealed class ProductsTests : TestBase
{
    [Test]
    public async Task CreateProduct_ThenGetProductDetails_ReturnsCreatedProduct()
    {
        var productId = await CatalogModule.ExecuteCommandAsync(new CreateProductCommand("kb-001", "Keyboard", 199.90m, "brl"));

        var product = await CatalogModule.ExecuteQueryAsync(new GetProductDetailsQuery(productId));

        Assert.That(product, Is.Not.Null);
        Assert.That(product!.Sku, Is.EqualTo("KB-001"));
        Assert.That(product.Name, Is.EqualTo("Keyboard"));
        Assert.That(product.PriceAmount, Is.EqualTo(199.90m));
        Assert.That(product.PriceCurrency, Is.EqualTo("BRL"));
        Assert.That(product.Status, Is.EqualTo("Active"));
    }

    [Test]
    public async Task CreateProduct_WithExistingSku_BreaksProductSkuMustBeUniqueRule()
    {
        await CatalogModule.ExecuteCommandAsync(new CreateProductCommand("KB-001", "Keyboard", 100m, "BRL"));

        BusinessRuleAssertions.AssertBrokenRuleAsync<ProductSkuMustBeUniqueRule>(() =>
            CatalogModule.ExecuteCommandAsync(new CreateProductCommand("KB-001", "Another keyboard", 100m, "BRL")));
    }

    [Test]
    public void CreateProduct_WithInvalidData_ThrowsInvalidCommandException()
    {
        var exception = Assert.ThrowsAsync<InvalidCommandException>(() =>
            CatalogModule.ExecuteCommandAsync(new CreateProductCommand(string.Empty, string.Empty, 10m, "BR")));

        Assert.That(exception?.Errors, Has.Count.EqualTo(3));
    }

    [Test]
    public async Task ChangeProductPrice_ThenGetProductDetails_ReturnsNewPrice()
    {
        var productId = await CatalogModule.ExecuteCommandAsync(new CreateProductCommand("KB-001", "Keyboard", 100m, "BRL"));

        await CatalogModule.ExecuteCommandAsync(new ChangeProductPriceCommand(productId, 120m, "BRL"));

        var product = await CatalogModule.ExecuteQueryAsync(new GetProductDetailsQuery(productId));
        Assert.That(product?.PriceAmount, Is.EqualTo(120m));
    }

    [Test]
    public void ChangeProductPrice_OfUnknownProduct_ThrowsNotFoundException()
    {
        Assert.ThrowsAsync<NotFoundException>(() =>
            CatalogModule.ExecuteCommandAsync(new ChangeProductPriceCommand(Guid.NewGuid(), 120m, "BRL")));
    }

    [Test]
    public async Task DiscontinueProduct_Twice_BreaksDiscontinuedProductCannotBeChangedRule()
    {
        var productId = await CatalogModule.ExecuteCommandAsync(new CreateProductCommand("KB-001", "Keyboard", 100m, "BRL"));
        await CatalogModule.ExecuteCommandAsync(new DiscontinueProductCommand(productId));

        BusinessRuleAssertions.AssertBrokenRuleAsync<DiscontinuedProductCannotBeChangedRule>(() =>
            CatalogModule.ExecuteCommandAsync(new DiscontinueProductCommand(productId)));
    }

    [Test]
    public async Task CreateProduct_AfterBackgroundProcessing_PublishesIntegrationEventAndSendsEmail()
    {
        var productId = await CatalogModule.ExecuteCommandAsync(new CreateProductCommand("KB-001", "Keyboard", 100m, "BRL"));

        // Outbox → ProductCreatedNotification handlers → integration event + internal command → e-mail.
        await ProcessBackgroundWorkAsync();

        var integrationEvent = EventsBus.GetLastPublished<ProductCreatedIntegrationEvent>();
        Assert.That(integrationEvent.ProductId, Is.EqualTo(productId));

        await EmailSender.Received(1).SendAsync(
            Arg.Is<EmailMessage>(message => message.Subject.Contains("Keyboard", StringComparison.Ordinal)),
            Arg.Any<CancellationToken>());
    }
}
