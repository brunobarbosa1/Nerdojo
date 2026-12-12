namespace Service.Kanban.Study.Modules.Quadro.Application.Cartoes.ObterQuadro;

public sealed class CartaoDto
{
    public Guid Id { get; init; }

    public required string Titulo { get; init; }

    public string? Descricao { get; init; }

    public required IReadOnlyList<TagDoCartaoDto> Tags { get; init; }
}
