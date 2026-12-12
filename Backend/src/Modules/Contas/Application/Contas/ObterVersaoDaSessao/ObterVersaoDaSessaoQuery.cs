using Service.Kanban.Study.BuildingBlocks.Application.Queries;

namespace Service.Kanban.Study.Modules.Contas.Application.Contas.ObterVersaoDaSessao;

public sealed record ObterVersaoDaSessaoQuery(Guid Conta) : IQuery<string?>;
