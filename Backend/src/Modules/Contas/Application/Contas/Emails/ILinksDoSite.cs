namespace Service.Kanban.Study.Modules.Contas.Application.Contas.Emails;

public interface ILinksDoSite
{
    string EsqueciASenha { get; }

    string ConfirmarEmail(TokenDaContaDto token);

    string RedefinirSenha(TokenDaContaDto token);
}
