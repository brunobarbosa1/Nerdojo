using Service.Kanban.Study.BuildingBlocks.Application.Commands;
using Service.Kanban.Study.Modules.Quadro.Domain.Tags;

namespace Service.Kanban.Study.Modules.Quadro.Application.Tags.ExcluirTag;

internal sealed class ExcluirTagCommandHandler(ITagRepository tagRepository) : ICommandHandler<ExcluirTagCommand>
{
    public async Task Handle(ExcluirTagCommand command, CancellationToken cancellationToken)
    {
        var tag = await tagRepository.ObterPorIdAsync(new TagId(command.TagId), cancellationToken);

        tag.Excluir();
        tagRepository.Remover(tag);
    }
}
