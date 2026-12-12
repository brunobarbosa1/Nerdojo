namespace Service.Kanban.Study.Modules.Quadro.Application.Cartoes.ObterQuadro;

internal sealed class CartaoDoQuadroRow
{
    public Guid Id { get; init; }

    public required string Titulo { get; init; }

    public string? Descricao { get; init; }

    public required string Coluna { get; init; }

    public required Guid[] TagIds { get; init; }
}
