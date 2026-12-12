namespace Service.Kanban.Study.Modules.Quadro.Application.Cartoes.ObterQuadro;

public sealed record QuadroDto(IReadOnlyList<ColunaDto> Colunas);
