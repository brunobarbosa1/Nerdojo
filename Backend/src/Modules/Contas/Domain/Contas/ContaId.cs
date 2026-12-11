using Service.Kanban.Study.BuildingBlocks.Domain;

namespace Service.Kanban.Study.Modules.Contas.Domain.Contas;

public sealed record ContaId : TypedIdValueBase
{
    public ContaId(Guid value)
        : base(value)
    {
    }
}
