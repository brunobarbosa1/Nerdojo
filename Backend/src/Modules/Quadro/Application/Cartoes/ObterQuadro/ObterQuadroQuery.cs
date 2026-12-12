using Service.Kanban.Study.BuildingBlocks.Application.Queries;

namespace Service.Kanban.Study.Modules.Quadro.Application.Cartoes.ObterQuadro;

public sealed record ObterQuadroQuery(IReadOnlyList<Guid> TagIds) : IQuery<QuadroDto>;
