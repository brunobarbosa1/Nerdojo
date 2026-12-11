namespace Service.Kanban.Study.Modules.Catalog.Domain.Products;

/// Collection-like access to the aggregate. Only aggregate roots have repositories.
/// GetByIdAsync throws NotFoundException (Application) when the product does not exist.
public interface IProductRepository
{
    Task AddAsync(Product product, CancellationToken cancellationToken);

    Task<Product> GetByIdAsync(ProductId productId, CancellationToken cancellationToken);
}
