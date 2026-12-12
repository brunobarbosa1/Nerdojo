namespace Service.Kanban.Study.Modules.Quadro.Application.Cartoes.ObterQuadro;

public sealed record CartaoDto
{
    public Guid Id { get; init; }

    public required string Titulo { get; init; }

    public string? Descricao { get; init; }

    public required string Coluna { get; init; }

    public required string Posicao { get; init; }

    public required Guid[] TagIds { get; init; }

    public DateTime CriadoEm { get; init; }

    public DateTime MovidoEm { get; init; }
}
