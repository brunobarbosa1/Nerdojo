using System.Text.RegularExpressions;

namespace Service.Kanban.Study.Modules.Contas.IntegrationTests.SeedWork;

public sealed partial record EmailRecebido(string Assunto, string Texto)
{
    public const string Confirmacao = "Confirme seu e-mail no Nerdojo";

    public const string Redefinicao = "Crie uma nova senha no Nerdojo";

    public const string TentativaDeCadastro = "Tentativa de cadastro no Nerdojo";

    public LinkRecebido Link
    {
        get
        {
            var partes = FormatoDoLink().Match(Texto);

            return partes.Success
                ? new LinkRecebido(partes.Groups["pagina"].Value, Guid.Parse(partes.Groups["conta"].Value), partes.Groups["token"].Value)
                : throw new InvalidOperationException("O e-mail não tem link com token.");
        }
    }

    [GeneratedRegex(@"(?<pagina>https?://\S+)#conta=(?<conta>[0-9a-f-]{36})&token=(?<token>[A-Za-z0-9_-]+)")]
    private static partial Regex FormatoDoLink();
}
