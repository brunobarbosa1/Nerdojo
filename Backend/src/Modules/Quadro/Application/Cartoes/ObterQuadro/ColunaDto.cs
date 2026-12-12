namespace Service.Kanban.Study.Modules.Quadro.Application.Cartoes.ObterQuadro;

public sealed class ColunaDto
{
    public required string Coluna { get; init; }

    public required IReadOnlyList<CartaoDto> Cartoes { get; init; }
}
