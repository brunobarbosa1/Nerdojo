using Service.Kanban.Study.BuildingBlocks.Application.Data;
using Service.Kanban.Study.Modules.Catalog.Domain.Products;
using Dapper;

namespace Service.Kanban.Study.Modules.Catalog.Application.Products;

/// Domain service implementation (interface declared in Domain). Registered automatically by convention.
/// The unique index on catalog.products(sku) is the last line of defence against races.
internal sealed class SkuUniquenessChecker(ISqlConnectionFactory sqlConnectionFactory) : ISkuUniquenessChecker
{
    public bool IsUnique(Sku sku)
    {
        const string sql = "SELECT NOT EXISTS (SELECT 1 FROM catalog.v_products WHERE sku = @Sku)";

        var connection = sqlConnectionFactory.GetOpenConnection();

        return connection.ExecuteScalar<bool>(sql, new { Sku = sku.Value });
    }
}
