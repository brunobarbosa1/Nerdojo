using Service.Kanban.Study.BuildingBlocks.Application.Exceptions;
using Service.Kanban.Study.Modules.Quadro.Domain.Tags;
using Microsoft.EntityFrameworkCore;

namespace Service.Kanban.Study.Modules.Quadro.Infrastructure.Domain.Tags;

internal sealed class TagRepository(QuadroContext context) : ITagRepository
{
    public async Task AdicionarAsync(Tag tag, CancellationToken cancellationToken) =>
        await context.Tags.AddAsync(tag, cancellationToken);

    public async Task<Tag> ObterPorIdAsync(TagId tagId, CancellationToken cancellationToken) =>
        await context.Tags.FirstOrDefaultAsync(tag => tag.Id == tagId, cancellationToken)
            ?? throw new NotFoundException(nameof(Tag), tagId.Value);

    public async Task<IReadOnlyList<Tag>> ObterPorIdsAsync(IReadOnlyCollection<TagId> tagIds, CancellationToken cancellationToken)
    {
        var tags = new List<Tag>(tagIds.Count);
        foreach (var tagId in tagIds)
        {
            tags.Add(await ObterPorIdAsync(tagId, cancellationToken));
        }

        return tags;
    }

    public async Task<int> ContarAsync(CancellationToken cancellationToken) =>
        await context.Tags.CountAsync(cancellationToken);

    public void Remover(Tag tag) => context.Tags.Remove(tag);
}
