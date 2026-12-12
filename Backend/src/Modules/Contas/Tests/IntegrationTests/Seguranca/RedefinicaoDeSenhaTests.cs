using System.Net;
using Service.Kanban.Study.Modules.Contas.IntegrationTests.SeedWork;

namespace Service.Kanban.Study.Modules.Contas.IntegrationTests.Seguranca;

[TestFixture]
public sealed class RedefinicaoDeSenhaTests : TestBase
{
    private const string NovaSenha = "senha-redefinida-1";

    [Test]
    public async Task RedefinirSenha_EncerraAsSessoesETrocaASenhaSemAbrirSessao()
    {
        var email = await NovaContaConfirmadaAsync();
        var tokenDaSessao = await EntrarERetornarTokenAsync(email, SenhaPadrao);
        using var cliente = NovoCliente(guardarCookies: false);
        var sessaoAntes = await ObterContaAtualComTokenAsync(cliente, tokenDaSessao);
        var link = await PedirLinkAsync(email);

        var redefinicao = await RedefinirAsync(link.Conta, link.Token);

        var sessaoDepois = await ObterContaAtualComTokenAsync(cliente, tokenDaSessao);
        var comSenhaAntiga = await EntrarAsync(cliente, email, SenhaPadrao);
        var comSenhaNova = await EntrarAsync(cliente, email, NovaSenha);
        Assert.Multiple(() =>
        {
            Assert.That(sessaoAntes.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(redefinicao.StatusCode, Is.EqualTo(HttpStatusCode.NoContent));
            Assert.That(CookieDeAcesso(redefinicao), Is.Null);
            Assert.That(sessaoDepois.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
            Assert.That(comSenhaAntiga.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
            Assert.That(comSenhaNova.StatusCode, Is.EqualTo(HttpStatusCode.NoContent));
        });
    }

    [Test]
    public async Task RedefinirSenha_DeContaCadastradaPorOutraPessoa_TiraOAcessoDeQuemCadastrou()
    {
        const string senhaDeQuemCadastrou = "senha-do-intruso-1";
        var email = await NovaContaAsync(senhaDeQuemCadastrou);
        var link = await PedirLinkAsync(email);

        await RedefinirAsync(link.Conta, link.Token);

        using var cliente = NovoCliente(guardarCookies: false);
        var intruso = await EntrarAsync(cliente, email, senhaDeQuemCadastrou);
        var dono = await EntrarAsync(cliente, email, NovaSenha);
        Assert.Multiple(() =>
        {
            Assert.That(intruso.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
            Assert.That(dono.StatusCode, Is.EqualTo(HttpStatusCode.NoContent));
        });
    }

    [Test]
    public async Task RedefinirSenha_ComLinkJaUsadoOuPedidoAntesDaTroca_Retorna400()
    {
        var email = await NovaContaConfirmadaAsync();
        var link = await PedirLinkAsync(email);
        var outroToken = await FabricaDeTokens.RedefinicaoAsync(link.Conta, TimeSpan.Zero);

        var primeira = await RedefinirAsync(link.Conta, link.Token);
        var segunda = await RedefinirAsync(link.Conta, link.Token);
        var comOutroLink = await RedefinirAsync(link.Conta, outroToken);

        Assert.Multiple(() =>
        {
            Assert.That(primeira.StatusCode, Is.EqualTo(HttpStatusCode.NoContent));
            Assert.That(segunda.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(comOutroLink.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        });
    }

    [Test]
    public async Task RedefinirSenha_ComOMesmoLinkVariasVezesAoMesmoTempo_SoUmaVale()
    {
        var email = await NovaContaConfirmadaAsync();
        var link = await PedirLinkAsync(email);

        var respostas = await Task.WhenAll(Enumerable.Range(1, 5).Select(_ => RedefinirAsync(link.Conta, link.Token)));

        Assert.Multiple(() =>
        {
            Assert.That(respostas.Count(resposta => resposta.StatusCode == HttpStatusCode.NoContent), Is.EqualTo(1));
            Assert.That(respostas.Select(resposta => (int)resposta.StatusCode), Has.All.LessThan(500));
        });
    }

    [Test]
    public async Task RedefinirSenha_ComLinkVencidoHaMinutos_Retorna400EPertoDeVencerRedefine()
    {
        var email = await NovaContaConfirmadaAsync();
        var link = await PedirLinkAsync(email);
        var vencido = await FabricaDeTokens.RedefinicaoAsync(link.Conta, TimeSpan.FromMinutes(61));
        var quaseVencido = await FabricaDeTokens.RedefinicaoAsync(link.Conta, TimeSpan.FromMinutes(59));

        var comVencido = await RedefinirAsync(link.Conta, vencido);
        var comQuaseVencido = await RedefinirAsync(link.Conta, quaseVencido);

        Assert.Multiple(() =>
        {
            Assert.That(comVencido.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(comQuaseVencido.StatusCode, Is.EqualTo(HttpStatusCode.NoContent));
        });
    }

    [Test]
    public async Task RedefinirSenha_ComTokenDeOutraContaOuDeConfirmacao_Retorna400EMantemASenha()
    {
        var email = await NovaContaConfirmadaAsync();
        var link = await PedirLinkAsync(email);
        var linkDeOutraConta = await PedirLinkAsync(await NovaContaConfirmadaAsync());
        var tokenDeConfirmacao = await FabricaDeTokens.ConfirmacaoAsync(link.Conta, TimeSpan.Zero);

        var comTokenDeOutraConta = await RedefinirAsync(link.Conta, linkDeOutraConta.Token);
        var comTokenDeConfirmacao = await RedefinirAsync(link.Conta, tokenDeConfirmacao);

        using var cliente = NovoCliente(guardarCookies: false);
        var comSenhaAntiga = await EntrarAsync(cliente, email, SenhaPadrao);
        Assert.Multiple(() =>
        {
            Assert.That(comTokenDeOutraConta.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(comTokenDeConfirmacao.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(comSenhaAntiga.StatusCode, Is.EqualTo(HttpStatusCode.NoContent));
        });
    }

    [Test]
    public async Task PedirLink_ComHeaderHostForjado_MontaOLinkComAUrlPublica()
    {
        var email = NovoEmail();
        using var cliente = NovoCliente(guardarCookies: false);
        cliente.DefaultRequestHeaders.Host = "site-do-atacante.exemplo";
        cliente.DefaultRequestHeaders.Add("X-Forwarded-Host", "site-do-atacante.exemplo");

        await CadastrarAsync(cliente, email);
        await PostarAsync(cliente, "esqueci-a-senha", new { email });

        var confirmacao = await ContasApi.CaixaDeEntrada.EsperarAsync(email, EmailRecebido.Confirmacao);
        var redefinicao = await ContasApi.CaixaDeEntrada.EsperarAsync(email, EmailRecebido.Redefinicao);
        Assert.Multiple(() =>
        {
            Assert.That(confirmacao.Link.Pagina, Is.EqualTo($"{ApiFactory.UrlPublica}/confirmar-email"));
            Assert.That(redefinicao.Link.Pagina, Is.EqualTo($"{ApiFactory.UrlPublica}/redefinir-senha"));
            Assert.That(confirmacao.Texto + redefinicao.Texto, Does.Not.Contain("atacante"));
        });
    }

    private static Task<HttpResponseMessage> RedefinirAsync(Guid conta, string token) =>
        PostarDeOutroIpAsync("redefinir-senha", new { conta, token, novaSenha = NovaSenha });

    private static async Task<LinkRecebido> PedirLinkAsync(string email)
    {
        await PostarDeOutroIpAsync("esqueci-a-senha", new { email });

        return (await ContasApi.CaixaDeEntrada.EsperarAsync(email, EmailRecebido.Redefinicao)).Link;
    }
}
