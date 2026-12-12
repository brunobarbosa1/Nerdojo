namespace Service.Kanban.Study.Modules.Quadro.Application.Tags.ObterTags;

public sealed class TagDto
{
    public Guid Id { get; init; }

    public required string Nome { get; init; }

    public required string Cor { get; init; }

    public int QuantidadeDeCartoes { get; init; }
}
