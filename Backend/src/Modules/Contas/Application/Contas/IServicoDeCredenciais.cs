using Service.Kanban.Study.Modules.Contas.Domain.Contas;

namespace Service.Kanban.Study.Modules.Contas.Application.Contas;

public interface IServicoDeCredenciais
{
    Task CriarAsync(ContaId contaId, string emailNormalizado, Senha senha, CancellationToken cancellationToken);

    Task<SessaoDaContaDto?> VerificarAsync(string email, string senha, CancellationToken cancellationToken);

    Task<SessaoDaContaDto?> TrocarSenhaAsync(ContaId contaId, string senhaAtual, Senha novaSenha, CancellationToken cancellationToken);

    Task EncerrarSessoesAsync(ContaId contaId, CancellationToken cancellationToken);
}
