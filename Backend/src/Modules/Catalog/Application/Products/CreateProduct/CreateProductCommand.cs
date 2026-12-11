using Service.Kanban.Study.BuildingBlocks.Application.Commands;

namespace Service.Kanban.Study.Modules.Catalog.Application.Products.CreateProduct;

public sealed record CreateProductCommand(
    string Sku,
    string Name,
    decimal PriceAmount,
    string PriceCurrency) : CommandBase<Guid>;
