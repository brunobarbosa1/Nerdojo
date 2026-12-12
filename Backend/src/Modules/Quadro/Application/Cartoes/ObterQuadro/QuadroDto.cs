namespace Service.Kanban.Study.Modules.Quadro.Application.Cartoes.ObterQuadro;

public sealed class QuadroDto
{
    public required IReadOnlyList<ColunaDto> Colunas { get; init; }
}
