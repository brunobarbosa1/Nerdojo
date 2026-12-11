using Service.Kanban.Study.BuildingBlocks.Application.Exceptions;
using Service.Kanban.Study.BuildingBlocks.Application.Tenancy;
using Service.Kanban.Study.BuildingBlocks.Testing.Integration;
using Service.Kanban.Study.Modules.Catalog.Application.Products.ChangeProductPrice;
using Service.Kanban.Study.Modules.Catalog.Application.Products.CreateProduct;
using Service.Kanban.Study.Modules.Catalog.Application.Products.GetProductDetails;
using Service.Kanban.Study.Modules.Catalog.Application.Products.GetProducts;
using Service.Kanban.Study.Modules.Catalog.Infrastructure.Configuration;
using Service.Kanban.Study.Modules.Catalog.IntegrationTests.SeedWork;
using Dapper;
using Npgsql;

namespace Service.Kanban.Study.Modules.Catalog.IntegrationTests.Tenancy;

/// ADR 0033: one customer account never reads, changes or collides with another one's data.
/// Every tenant-scoped module keeps a fixture like this one.
[TestFixture]
public sealed class TenantIsolationTests : TestBase
{
    [Test]
    public async Task GetProductDetails_OfAnotherTenantsProduct_ReturnsNothing()
    {
        var productId = await CatalogModule.ExecuteCommandAsync(new CreateProductCommand("KB-001", "Keyboard", 100m, "BRL"));

        SwitchToTenant(Guid.NewGuid());
        var product = await CatalogModule.ExecuteQueryAsync(new GetProductDetailsQuery(productId));
        var products = await CatalogModule.ExecuteQueryAsync(new GetProductsQuery());

        Assert.That(product, Is.Null);
        Assert.That(products, Is.Empty);
    }

    [Test]
    public async Task ChangeProductPrice_OfAnotherTenantsProduct_ThrowsNotFoundException()
    {
        var productId = await CatalogModule.ExecuteCommandAsync(new CreateProductCommand("KB-001", "Keyboard", 100m, "BRL"));

        SwitchToTenant(Guid.NewGuid());

        Assert.ThrowsAsync<NotFoundException>(() =>
            CatalogModule.ExecuteCommandAsync(new ChangeProductPriceCommand(productId, 120m, "BRL")));
    }

    [Test]
    public async Task CreateProduct_WithSkuUsedByAnotherTenant_Succeeds()
    {
        await CatalogModule.ExecuteCommandAsync(new CreateProductCommand("KB-001", "Keyboard", 100m, "BRL"));

        SwitchToTenant(Guid.NewGuid());
        var productId = await CatalogModule.ExecuteCommandAsync(new CreateProductCommand("KB-001", "Keyboard", 100m, "BRL"));

        Assert.That(productId, Is.Not.EqualTo(Guid.Empty));
    }

    [Test]
    public void ExecuteQuery_WithoutTenant_ThrowsTenantNotResolvedException()
    {
        Assert.ThrowsAsync<TenantNotResolvedException>(() =>
            CatalogModuleWithoutTenant().ExecuteQueryAsync(new GetProductsQuery()));
    }

    [Test]
    public async Task BackgroundProcessing_KeepsTheTenantOfTheOriginalRequest()
    {
        await CatalogModule.ExecuteCommandAsync(new CreateProductCommand("KB-001", "Keyboard", 100m, "BRL"));

        await ProcessBackgroundWorkAsync();

        await using var connection = new NpgsqlConnection(CatalogDatabase.Database.ConnectionString);
        var outboxTenants = await connection.QueryAsync<Guid?>($"SELECT tenant_id FROM {CatalogStartup.Schema}.outbox_messages");
        var commandTenants = await connection.QueryAsync<Guid?>($"SELECT tenant_id FROM {CatalogStartup.Schema}.internal_commands");

        Assert.That(outboxTenants, Is.Not.Empty.And.All.EqualTo(TenantId));
        Assert.That(commandTenants, Is.Not.Empty.And.All.EqualTo(TenantId));
    }

    [Test]
    public Task EveryView_FiltersByTenant() =>
        TenantIsolationAssertions.AssertEveryViewFiltersByTenantAsync(
            CatalogDatabase.Database.ConnectionString,
            CatalogStartup.Schema);
}
