using Service.Kanban.Study.BuildingBlocks.Application.Commands;
using Service.Kanban.Study.Modules.Quadro.Domain.Cartoes;
using Service.Kanban.Study.Modules.Quadro.Domain.Tags;

namespace Service.Kanban.Study.Modules.Quadro.Application.Cartoes.EditarCartao;

internal sealed class EditarCartaoCommandHandler(
    ICartaoRepository cartaoRepository,
    ITagRepository tagRepository) : ICommandHandler<EditarCartaoCommand>
{
    public async Task Handle(EditarCartaoCommand command, CancellationToken cancellationToken)
    {
        var cartao = await cartaoRepository.ObterPorIdAsync(new CartaoId(command.CartaoId), cancellationToken);
        var tags = await tagRepository.ObterPorIdsAsync(
            command.TagIds.Select(tagId => new TagId(tagId)).ToList(),
            cancellationToken);

        cartao.Editar(command.Titulo, command.Descricao, tags.Select(tag => tag.Id).ToList());
    }
}
