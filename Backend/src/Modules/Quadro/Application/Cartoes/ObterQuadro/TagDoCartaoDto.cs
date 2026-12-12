namespace Service.Kanban.Study.Modules.Quadro.Application.Cartoes.ObterQuadro;

public sealed class TagDoCartaoDto
{
    public Guid Id { get; init; }

    public required string Nome { get; init; }

    public required string Cor { get; init; }
}
