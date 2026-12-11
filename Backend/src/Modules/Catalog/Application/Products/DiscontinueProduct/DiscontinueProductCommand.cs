using Service.Kanban.Study.BuildingBlocks.Application.Commands;

namespace Service.Kanban.Study.Modules.Catalog.Application.Products.DiscontinueProduct;

public sealed record DiscontinueProductCommand(Guid ProductId) : CommandBase;
