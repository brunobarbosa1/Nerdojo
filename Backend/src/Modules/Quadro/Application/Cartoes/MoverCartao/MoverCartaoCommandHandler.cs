using Service.Kanban.Study.BuildingBlocks.Application.Commands;
using Service.Kanban.Study.Modules.Quadro.Domain.Cartoes;

namespace Service.Kanban.Study.Modules.Quadro.Application.Cartoes.MoverCartao;

internal sealed class MoverCartaoCommandHandler(ICartaoRepository cartaoRepository) : ICommandHandler<MoverCartaoCommand>
{
    public async Task Handle(MoverCartaoCommand command, CancellationToken cancellationToken)
    {
        var coluna = Enum.Parse<Coluna>(command.Coluna);
        var cartao = await cartaoRepository.ObterPorIdAsync(new CartaoId(command.CartaoId), cancellationToken);
        var antesDe = await ObterVizinhoAsync(command.AntesDeCartaoId, cancellationToken);
        var depoisDe = await ObterVizinhoAsync(command.DepoisDeCartaoId, cancellationToken);
        var cartoesDaColuna = await cartaoRepository.ObterDaColunaAsync(coluna, cancellationToken);

        cartao.MoverPara(coluna, antesDe, depoisDe, cartoesDaColuna);
    }

    private async Task<Cartao?> ObterVizinhoAsync(Guid? cartaoId, CancellationToken cancellationToken) =>
        cartaoId is null ? null : await cartaoRepository.ObterPorIdAsync(new CartaoId(cartaoId.Value), cancellationToken);
}
