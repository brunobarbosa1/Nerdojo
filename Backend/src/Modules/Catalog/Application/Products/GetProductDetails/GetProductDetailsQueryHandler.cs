using Service.Kanban.Study.BuildingBlocks.Application.Data;
using Service.Kanban.Study.BuildingBlocks.Application.Queries;
using Dapper;

namespace Service.Kanban.Study.Modules.Catalog.Application.Products.GetProductDetails;

/// Read model (ADR 0009): raw SQL over the module's views, aliases via nameof, no domain objects.
internal sealed class GetProductDetailsQueryHandler(ISqlConnectionFactory sqlConnectionFactory)
    : IQueryHandler<GetProductDetailsQuery, ProductDetailsDto?>
{
    public async Task<ProductDetailsDto?> Handle(GetProductDetailsQuery query, CancellationToken cancellationToken)
    {
        const string sql = $"""
            SELECT product.id AS "{nameof(ProductDetailsDto.Id)}",
                   product.sku AS "{nameof(ProductDetailsDto.Sku)}",
                   product.name AS "{nameof(ProductDetailsDto.Name)}",
                   product.price_amount AS "{nameof(ProductDetailsDto.PriceAmount)}",
                   product.price_currency AS "{nameof(ProductDetailsDto.PriceCurrency)}",
                   product.status AS "{nameof(ProductDetailsDto.Status)}",
                   product.created_at AS "{nameof(ProductDetailsDto.CreatedAt)}"
            FROM catalog.v_products AS product
            WHERE product.id = @ProductId
            """;

        var connection = sqlConnectionFactory.GetOpenConnection();

        return await connection.QuerySingleOrDefaultAsync<ProductDetailsDto>(
            new CommandDefinition(sql, new { query.ProductId }, cancellationToken: cancellationToken));
    }
}
