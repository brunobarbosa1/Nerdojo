using Service.Kanban.Study.BuildingBlocks.Domain;

namespace Service.Kanban.Study.Modules.Catalog.Domain.Products;

public sealed record ProductId : TypedIdValueBase
{
    public ProductId(Guid value)
        : base(value)
    {
    }
}
