using Service.Kanban.Study.BuildingBlocks.Application.Exceptions;
using Service.Kanban.Study.Modules.Quadro.Domain.Cartoes;
using Service.Kanban.Study.Modules.Quadro.Domain.Tags;
using Microsoft.EntityFrameworkCore;

namespace Service.Kanban.Study.Modules.Quadro.Infrastructure.Domain.Cartoes;

internal sealed class CartaoRepository(QuadroContext context) : ICartaoRepository
{
    public async Task AdicionarAsync(Cartao cartao, CancellationToken cancellationToken) =>
        await context.Cartoes.AddAsync(cartao, cancellationToken);

    public async Task<Cartao> ObterPorIdAsync(CartaoId cartaoId, CancellationToken cancellationToken) =>
        await context.Cartoes.FirstOrDefaultAsync(cartao => cartao.Id == cartaoId, cancellationToken)
            ?? throw new NotFoundException(nameof(Cartao), cartaoId.Value);

    public async Task<Cartao?> ObterUltimoDaColunaAsync(Coluna coluna, CancellationToken cancellationToken) =>
        await context.Cartoes
            .Where(cartao => EF.Property<Coluna>(cartao, "_coluna") == coluna)
            .OrderByDescending(cartao => EF.Property<Posicao>(cartao, "_posicao").Valor)
            .ThenByDescending(cartao => cartao.Id)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyList<Cartao>> ObterDaColunaAsync(Coluna coluna, CancellationToken cancellationToken) =>
        await context.Cartoes
            .Where(cartao => EF.Property<Coluna>(cartao, "_coluna") == coluna)
            .OrderBy(cartao => EF.Property<Posicao>(cartao, "_posicao").Valor)
            .ThenBy(cartao => cartao.Id)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Cartao>> ObterComTagAsync(TagId tagId, CancellationToken cancellationToken) =>
        await context.Cartoes
            .Where(cartao => EF.Property<List<TagId>>(cartao, "_tagIds").Contains(tagId))
            .ToListAsync(cancellationToken);

    public async Task<int> ContarAsync(CancellationToken cancellationToken) =>
        await context.Cartoes.CountAsync(cancellationToken);

    public void Remover(Cartao cartao) => context.Cartoes.Remove(cartao);
}
