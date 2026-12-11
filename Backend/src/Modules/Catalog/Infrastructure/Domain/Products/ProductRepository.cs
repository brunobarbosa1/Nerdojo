using Service.Kanban.Study.BuildingBlocks.Application.Exceptions;
using Service.Kanban.Study.Modules.Catalog.Domain.Products;
using Microsoft.EntityFrameworkCore;

namespace Service.Kanban.Study.Modules.Catalog.Infrastructure.Domain.Products;

/// Repositories only add and load aggregates. They never save: the command pipeline commits.
internal sealed class ProductRepository(CatalogContext context) : IProductRepository
{
    public async Task AddAsync(Product product, CancellationToken cancellationToken)
    {
        await context.Products.AddAsync(product, cancellationToken);
    }

    public async Task<Product> GetByIdAsync(ProductId productId, CancellationToken cancellationToken)
    {
        return await context.Products.FirstOrDefaultAsync(product => product.Id == productId, cancellationToken)
            ?? throw new NotFoundException(nameof(Product), productId.Value);
    }
}
