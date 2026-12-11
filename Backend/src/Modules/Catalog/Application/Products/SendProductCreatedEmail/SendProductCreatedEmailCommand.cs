using Service.Kanban.Study.BuildingBlocks.Application.Commands;

namespace Service.Kanban.Study.Modules.Catalog.Application.Products.SendProductCreatedEmail;

/// Internal command: carries all the data it needs (there is no user context in background processing).
internal sealed record SendProductCreatedEmailCommand(Guid Id, Guid ProductId, string Sku, string Name)
    : InternalCommandBase(Id);
