namespace Service.Kanban.Study.Modules.Catalog.Domain.Products;

/// Domain service: a question the aggregate cannot answer alone. Declared in Domain, implemented in Application.
public interface ISkuUniquenessChecker
{
    bool IsUnique(Sku sku);
}
