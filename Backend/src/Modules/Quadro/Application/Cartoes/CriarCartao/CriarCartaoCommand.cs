using Service.Kanban.Study.BuildingBlocks.Application.Commands;

namespace Service.Kanban.Study.Modules.Quadro.Application.Cartoes.CriarCartao;

public sealed record CriarCartaoCommand(string Titulo, string? Descricao, IReadOnlyList<Guid> TagIds, string? Coluna)
    : CommandBase<Guid>;
