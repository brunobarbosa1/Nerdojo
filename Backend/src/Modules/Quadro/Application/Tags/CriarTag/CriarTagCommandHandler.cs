using Service.Kanban.Study.BuildingBlocks.Application.Commands;
using Service.Kanban.Study.Modules.Quadro.Domain.Tags;

namespace Service.Kanban.Study.Modules.Quadro.Application.Tags.CriarTag;

internal sealed class CriarTagCommandHandler(
    ITagRepository tagRepository,
    IVerificadorDeNomeDeTag verificador) : ICommandHandler<CriarTagCommand, Guid>
{
    public async Task<Guid> Handle(CriarTagCommand command, CancellationToken cancellationToken)
    {
        var quantidadeDeTagsNoQuadro = await tagRepository.ContarAsync(cancellationToken);
        var tag = Tag.Criar(command.Nome, Cor.Criar(command.Cor), quantidadeDeTagsNoQuadro, verificador);

        await tagRepository.AdicionarAsync(tag, cancellationToken);

        return tag.Id.Value;
    }
}
