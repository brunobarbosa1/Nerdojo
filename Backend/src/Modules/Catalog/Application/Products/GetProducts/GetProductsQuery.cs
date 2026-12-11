using Service.Kanban.Study.BuildingBlocks.Application.Queries;

namespace Service.Kanban.Study.Modules.Catalog.Application.Products.GetProducts;

public sealed record GetProductsQuery : IQuery<IReadOnlyList<ProductListItemDto>>;
