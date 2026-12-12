using Service.Kanban.Study.Modules.Contas.Application.Contas;
using Service.Kanban.Study.Modules.Contas.Application.Contas.Emails;

namespace Service.Kanban.Study.Modules.Contas.Infrastructure.Emails;

internal sealed class LinksDoSite(ContasOptions options) : ILinksDoSite
{
    public string EsqueciASenha => Pagina("esqueci-a-senha");

    public string ConfirmarEmail(TokenDaContaDto token) => ComToken("confirmar-email", token);

    public string RedefinirSenha(TokenDaContaDto token) => ComToken("redefinir-senha", token);

    private string Pagina(string caminho) => $"{options.UrlPublica.TrimEnd('/')}/{caminho}";

    private string ComToken(string caminho, TokenDaContaDto token) =>
        $"{Pagina(caminho)}#conta={token.ContaId}&token={token.Token}";
}
