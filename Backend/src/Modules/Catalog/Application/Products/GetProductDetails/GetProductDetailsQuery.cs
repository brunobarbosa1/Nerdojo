using Service.Kanban.Study.BuildingBlocks.Application.Queries;

namespace Service.Kanban.Study.Modules.Catalog.Application.Products.GetProductDetails;

public sealed record GetProductDetailsQuery(Guid ProductId) : IQuery<ProductDetailsDto?>;
