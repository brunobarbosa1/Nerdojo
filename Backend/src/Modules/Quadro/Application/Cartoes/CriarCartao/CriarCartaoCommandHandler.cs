using Service.Kanban.Study.BuildingBlocks.Application.Commands;
using Service.Kanban.Study.Modules.Quadro.Domain.Cartoes;
using Service.Kanban.Study.Modules.Quadro.Domain.Tags;

namespace Service.Kanban.Study.Modules.Quadro.Application.Cartoes.CriarCartao;

internal sealed class CriarCartaoCommandHandler(
    ICartaoRepository cartaoRepository,
    ITagRepository tagRepository) : ICommandHandler<CriarCartaoCommand, Guid>
{
    public async Task<Guid> Handle(CriarCartaoCommand command, CancellationToken cancellationToken)
    {
        var coluna = command.Coluna is null ? Cartao.ColunaInicial : Enum.Parse<Coluna>(command.Coluna);
        var tags = await tagRepository.ObterPorIdsAsync(
            command.TagIds.Select(tagId => new TagId(tagId)).ToList(),
            cancellationToken);
        var ultimoCartaoDaColuna = await cartaoRepository.ObterUltimoDaColunaAsync(coluna, cancellationToken);
        var quantidadeDeCartoesNoQuadro = await cartaoRepository.ContarAsync(cancellationToken);

        var cartao = Cartao.Criar(
            command.Titulo,
            command.Descricao,
            coluna,
            tags.Select(tag => tag.Id).ToList(),
            ultimoCartaoDaColuna,
            quantidadeDeCartoesNoQuadro);

        await cartaoRepository.AdicionarAsync(cartao, cancellationToken);

        return cartao.Id.Value;
    }
}
