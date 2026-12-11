using Service.Kanban.Study.BuildingBlocks.Application.Data;
using Service.Kanban.Study.BuildingBlocks.Application.Queries;
using Dapper;

namespace Service.Kanban.Study.Modules.Catalog.Application.Products.GetProducts;

internal sealed class GetProductsQueryHandler(ISqlConnectionFactory sqlConnectionFactory)
    : IQueryHandler<GetProductsQuery, IReadOnlyList<ProductListItemDto>>
{
    public async Task<IReadOnlyList<ProductListItemDto>> Handle(GetProductsQuery query, CancellationToken cancellationToken)
    {
        const string sql = $"""
            SELECT product.id AS "{nameof(ProductListItemDto.Id)}",
                   product.sku AS "{nameof(ProductListItemDto.Sku)}",
                   product.name AS "{nameof(ProductListItemDto.Name)}",
                   product.price_amount AS "{nameof(ProductListItemDto.PriceAmount)}",
                   product.price_currency AS "{nameof(ProductListItemDto.PriceCurrency)}",
                   product.status AS "{nameof(ProductListItemDto.Status)}"
            FROM catalog.v_products AS product
            ORDER BY product.name
            """;

        var connection = sqlConnectionFactory.GetOpenConnection();
        var products = await connection.QueryAsync<ProductListItemDto>(
            new CommandDefinition(sql, cancellationToken: cancellationToken));

        return products.AsList();
    }
}
