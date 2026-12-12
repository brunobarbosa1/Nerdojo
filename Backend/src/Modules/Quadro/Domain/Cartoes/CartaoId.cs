using Service.Kanban.Study.BuildingBlocks.Domain;

namespace Service.Kanban.Study.Modules.Quadro.Domain.Cartoes;

public sealed record CartaoId : TypedIdValueBase
{
    public CartaoId(Guid value)
        : base(value)
    {
    }
}
