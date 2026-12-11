using Service.Kanban.Study.Modules.Contas.Domain.Contas;

namespace Service.Kanban.Study.Modules.Contas.Infrastructure.Domain.Contas;

internal sealed class ContaRepository(ContasContext context) : IContaRepository
{
    public async Task AdicionarAsync(Conta conta, CancellationToken cancellationToken) =>
        await context.Contas.AddAsync(conta, cancellationToken);
}
