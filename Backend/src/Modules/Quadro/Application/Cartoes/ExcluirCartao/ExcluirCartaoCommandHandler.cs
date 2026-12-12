using Service.Kanban.Study.BuildingBlocks.Application.Commands;
using Service.Kanban.Study.Modules.Quadro.Domain.Cartoes;

namespace Service.Kanban.Study.Modules.Quadro.Application.Cartoes.ExcluirCartao;

internal sealed class ExcluirCartaoCommandHandler(ICartaoRepository cartaoRepository) : ICommandHandler<ExcluirCartaoCommand>
{
    public async Task Handle(ExcluirCartaoCommand command, CancellationToken cancellationToken)
    {
        var cartao = await cartaoRepository.ObterPorIdAsync(new CartaoId(command.CartaoId), cancellationToken);

        cartao.Excluir();
        cartaoRepository.Remover(cartao);
    }
}
