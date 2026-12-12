using Service.Kanban.Study.BuildingBlocks.Application.Commands;
using Service.Kanban.Study.Modules.Quadro.Domain.Tags;

namespace Service.Kanban.Study.Modules.Quadro.Application.Tags.EditarTag;

internal sealed class EditarTagCommandHandler(
    ITagRepository tagRepository,
    IVerificadorDeNomeDeTag verificador) : ICommandHandler<EditarTagCommand>
{
    public async Task Handle(EditarTagCommand command, CancellationToken cancellationToken)
    {
        var cor = Cor.Criar(command.Cor);
        var tag = await tagRepository.ObterPorIdAsync(new TagId(command.TagId), cancellationToken);

        tag.Renomear(command.Nome, verificador);
        tag.AlterarCor(cor);
    }
}
