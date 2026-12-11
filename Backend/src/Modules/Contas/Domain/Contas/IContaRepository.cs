namespace Service.Kanban.Study.Modules.Contas.Domain.Contas;

public interface IContaRepository
{
    Task AdicionarAsync(Conta conta, CancellationToken cancellationToken);
}
