using Service.Kanban.Study.API.Configuration.Authorization;
using Service.Kanban.Study.Modules.Catalog.Application.Contracts;
using Service.Kanban.Study.Modules.Catalog.Application.Products.ChangeProductPrice;
using Service.Kanban.Study.Modules.Catalog.Application.Products.CreateProduct;
using Service.Kanban.Study.Modules.Catalog.Application.Products.DiscontinueProduct;
using Service.Kanban.Study.Modules.Catalog.Application.Products.GetProductDetails;
using Service.Kanban.Study.Modules.Catalog.Application.Products.GetProducts;
using Microsoft.AspNetCore.Mvc;

namespace Service.Kanban.Study.API.Modules.Catalog.Products;

/// Controllers are thin (ADR 0005): request → command/query → module facade → result.
/// One controller per aggregate (resource). Every action has [HasPermission] (or [AllowAnonymous]);
/// the startup guard enforces it. No business logic, no data access here.
[ApiController]
[Route("api/catalog/products")]
public sealed class ProductsController(ICatalogModule catalogModule) : ControllerBase
{
    [HttpPost]
    [HasPermission(CatalogPermissions.CreateProduct)]
    [ProducesResponseType<Guid>(StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateProduct(CreateProductRequest request, CancellationToken cancellationToken)
    {
        var productId = await catalogModule.ExecuteCommandAsync(
            new CreateProductCommand(request.Sku, request.Name, request.PriceAmount, request.PriceCurrency),
            cancellationToken);

        return CreatedAtAction(nameof(GetProductDetails), new { productId }, productId);
    }

    [HttpPut("{productId:guid}/price")]
    [HasPermission(CatalogPermissions.ChangeProductPrice)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> ChangeProductPrice(
        Guid productId,
        ChangeProductPriceRequest request,
        CancellationToken cancellationToken)
    {
        await catalogModule.ExecuteCommandAsync(
            new ChangeProductPriceCommand(productId, request.PriceAmount, request.PriceCurrency),
            cancellationToken);

        return NoContent();
    }

    [HttpPost("{productId:guid}/discontinue")]
    [HasPermission(CatalogPermissions.DiscontinueProduct)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DiscontinueProduct(Guid productId, CancellationToken cancellationToken)
    {
        await catalogModule.ExecuteCommandAsync(new DiscontinueProductCommand(productId), cancellationToken);

        return NoContent();
    }

    [HttpGet("{productId:guid}")]
    [HasPermission(CatalogPermissions.GetProducts)]
    [ProducesResponseType<ProductDetailsDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductDetailsDto>> GetProductDetails(Guid productId, CancellationToken cancellationToken)
    {
        var product = await catalogModule.ExecuteQueryAsync(new GetProductDetailsQuery(productId), cancellationToken);

        return product is null ? NotFound() : Ok(product);
    }

    [HttpGet]
    [HasPermission(CatalogPermissions.GetProducts)]
    [ProducesResponseType<IReadOnlyList<ProductListItemDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ProductListItemDto>>> GetProducts(CancellationToken cancellationToken)
    {
        var products = await catalogModule.ExecuteQueryAsync(new GetProductsQuery(), cancellationToken);

        return Ok(products);
    }
}
