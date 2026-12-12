namespace Service.Kanban.Study.Modules.Quadro.Application.Cartoes.ObterQuadro;

public sealed record ColunaDto(string Coluna, IReadOnlyList<CartaoDto> Cartoes);
