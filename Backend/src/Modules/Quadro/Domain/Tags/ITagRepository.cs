namespace Service.Kanban.Study.Modules.Quadro.Domain.Tags;

public interface ITagRepository
{
    Task AdicionarAsync(Tag tag, CancellationToken cancellationToken);

    Task<Tag> ObterPorIdAsync(TagId tagId, CancellationToken cancellationToken);

    Task<IReadOnlyList<Tag>> ObterPorIdsAsync(IReadOnlyCollection<TagId> tagIds, CancellationToken cancellationToken);

    Task<int> ContarAsync(CancellationToken cancellationToken);

    void Remover(Tag tag);
}
