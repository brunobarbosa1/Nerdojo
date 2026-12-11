using Service.Kanban.Study.BuildingBlocks.Domain;

namespace Service.Kanban.Study.Modules.Catalog.Domain.Products;

public sealed record PriceChangeId : TypedIdValueBase
{
    public PriceChangeId(Guid value)
        : base(value)
    {
    }
}
