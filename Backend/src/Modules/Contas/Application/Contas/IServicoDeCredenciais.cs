using Service.Kanban.Study.Modules.Contas.Domain.Contas;

namespace Service.Kanban.Study.Modules.Contas.Application.Contas;

public interface IServicoDeCredenciais
{
    Task CriarAsync(ContaId contaId, string emailNormalizado, Senha senha, CancellationToken cancellationToken);

    Task<Guid?> VerificarAsync(string email, string senha, CancellationToken cancellationToken);
}
