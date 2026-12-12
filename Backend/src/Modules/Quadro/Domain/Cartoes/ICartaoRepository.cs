using Service.Kanban.Study.Modules.Quadro.Domain.Tags;

namespace Service.Kanban.Study.Modules.Quadro.Domain.Cartoes;

public interface ICartaoRepository
{
    Task AdicionarAsync(Cartao cartao, CancellationToken cancellationToken);

    Task<Cartao> ObterPorIdAsync(CartaoId cartaoId, CancellationToken cancellationToken);

    Task<Cartao?> ObterUltimoDaColunaAsync(Coluna coluna, CancellationToken cancellationToken);

    Task<IReadOnlyList<Cartao>> ObterDaColunaAsync(Coluna coluna, CancellationToken cancellationToken);

    Task<IReadOnlyList<Cartao>> ObterComTagAsync(TagId tagId, CancellationToken cancellationToken);

    Task<int> ContarAsync(CancellationToken cancellationToken);

    void Remover(Cartao cartao);
}
