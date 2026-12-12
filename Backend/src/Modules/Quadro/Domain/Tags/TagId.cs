using Service.Kanban.Study.BuildingBlocks.Domain;

namespace Service.Kanban.Study.Modules.Quadro.Domain.Tags;

public sealed record TagId : TypedIdValueBase
{
    public TagId(Guid value)
        : base(value)
    {
    }
}
