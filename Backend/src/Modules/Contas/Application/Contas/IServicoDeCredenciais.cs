using Service.Kanban.Study.Modules.Contas.Domain.Contas;

namespace Service.Kanban.Study.Modules.Contas.Application.Contas;

public interface IServicoDeCredenciais
{
    Task CriarAsync(ContaId contaId, string emailNormalizado, Senha senha, CancellationToken cancellationToken);

    Task<SessaoDaContaDto?> VerificarAsync(string email, string senha, CancellationToken cancellationToken);

    Task<SessaoDaContaDto?> TrocarSenhaAsync(ContaId contaId, string senhaAtual, Senha novaSenha, CancellationToken cancellationToken);

    Task EncerrarSessoesAsync(ContaId contaId, CancellationToken cancellationToken);

    void CalcularHashDescartavel(Senha senha);

    Task<TokenDaContaDto?> GerarTokenDeConfirmacaoAsync(string email, CancellationToken cancellationToken);

    Task<bool> ConfirmarEmailAsync(ContaId contaId, string token, string senha, CancellationToken cancellationToken);

    Task<TokenDaContaDto?> GerarTokenDeRedefinicaoAsync(string email, CancellationToken cancellationToken);

    Task<bool> RedefinirSenhaAsync(ContaId contaId, string token, Senha novaSenha, CancellationToken cancellationToken);
}
