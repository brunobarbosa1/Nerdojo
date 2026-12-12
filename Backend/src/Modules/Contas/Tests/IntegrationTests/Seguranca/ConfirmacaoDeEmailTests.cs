using System.Net;
using Service.Kanban.Study.Modules.Contas.IntegrationTests.SeedWork;

namespace Service.Kanban.Study.Modules.Contas.IntegrationTests.Seguranca;

[TestFixture]
public sealed class ConfirmacaoDeEmailTests : TestBase
{
    [Test]
    public async Task Entrar_AntesDeConfirmarOEmail_DaAMesmaRespostaDoLoginInvalidoEDepoisEntra()
    {
        var email = await NovaContaAsync();
        var link = await LinkDeConfirmacaoAsync(email);
        using var cliente = NovoCliente(guardarCookies: false);

        var antes = await EntrarAsync(cliente, email, SenhaPadrao);
        var comSenhaErrada = await EntrarAsync(cliente, email, "senha-errada-1234");
        var confirmacao = await ConfirmarAsync(link.Conta, link.Token);
        var depois = await EntrarAsync(cliente, email, SenhaPadrao);

        Assert.Multiple(() =>
        {
            Assert.That(antes.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
            Assert.That(CookieDeAcesso(antes), Is.Null);
            Assert.That(confirmacao.StatusCode, Is.EqualTo(HttpStatusCode.NoContent));
            Assert.That(CookieDeAcesso(confirmacao), Is.Null);
            Assert.That(depois.StatusCode, Is.EqualTo(HttpStatusCode.NoContent));
        });
        await ConferirMesmaRespostaAsync(comSenhaErrada, antes);
    }

    [Test]
    public async Task Confirmar_ComOLinkCertoESenhaErrada_RecusaComoLinkInvalido()
    {
        var email = await NovaContaAsync();
        var link = await LinkDeConfirmacaoAsync(email);

        var comSenhaErrada = await ConfirmarAsync(link.Conta, link.Token, "senha-errada-1234");
        var comTokenInventado = await ConfirmarAsync(link.Conta, "dG9rZW4taW52ZW50YWRv");
        var comContaInexistente = await ConfirmarAsync(Guid.NewGuid(), link.Token);

        using var cliente = NovoCliente(guardarCookies: false);
        var login = await EntrarAsync(cliente, email, SenhaPadrao);
        Assert.That(comSenhaErrada.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        Assert.That(login.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
        await ConferirMesmaRespostaAsync(comSenhaErrada, comTokenInventado);
        await ConferirMesmaRespostaAsync(comSenhaErrada, comContaInexistente);
    }

    [Test]
    public async Task Confirmar_ComLinkJaUsado_Retorna400()
    {
        var link = await LinkDeConfirmacaoAsync(await NovaContaAsync());

        var primeira = await ConfirmarAsync(link.Conta, link.Token);
        var segunda = await ConfirmarAsync(link.Conta, link.Token);

        Assert.Multiple(() =>
        {
            Assert.That(primeira.StatusCode, Is.EqualTo(HttpStatusCode.NoContent));
            Assert.That(segunda.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        });
    }

    [Test]
    public async Task Confirmar_ComLinkVencidoHaMinutos_Retorna400EPertoDeVencerConfirma()
    {
        var link = await LinkDeConfirmacaoAsync(await NovaContaAsync());
        var vencido = await FabricaDeTokens.ConfirmacaoAsync(link.Conta, TimeSpan.FromHours(24).Add(TimeSpan.FromMinutes(1)));
        var quaseVencido = await FabricaDeTokens.ConfirmacaoAsync(link.Conta, TimeSpan.FromHours(24).Subtract(TimeSpan.FromMinutes(1)));

        var comVencido = await ConfirmarAsync(link.Conta, vencido);
        var comQuaseVencido = await ConfirmarAsync(link.Conta, quaseVencido);

        Assert.Multiple(() =>
        {
            Assert.That(comVencido.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(comQuaseVencido.StatusCode, Is.EqualTo(HttpStatusCode.NoContent));
        });
    }

    [Test]
    public async Task Confirmar_ComTokenDeOutraContaOuDeRedefinicao_Retorna400()
    {
        var link = await LinkDeConfirmacaoAsync(await NovaContaAsync());
        var linkDeOutraConta = await LinkDeConfirmacaoAsync(await NovaContaAsync());
        var tokenDeRedefinicao = await FabricaDeTokens.RedefinicaoAsync(link.Conta, TimeSpan.Zero);

        var comTokenDeOutraConta = await ConfirmarAsync(link.Conta, linkDeOutraConta.Token);
        var comTokenDeRedefinicao = await ConfirmarAsync(link.Conta, tokenDeRedefinicao);

        Assert.Multiple(() =>
        {
            Assert.That(comTokenDeOutraConta.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(comTokenDeRedefinicao.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        });
    }

    [Test]
    public async Task Confirmar_ComOMesmoLinkVariasVezesAoMesmoTempo_SoUmaVale()
    {
        var link = await LinkDeConfirmacaoAsync(await NovaContaAsync());

        var respostas = await Task.WhenAll(Enumerable.Range(1, 5).Select(_ => ConfirmarAsync(link.Conta, link.Token)));

        Assert.Multiple(() =>
        {
            Assert.That(respostas.Count(resposta => resposta.StatusCode == HttpStatusCode.NoContent), Is.EqualTo(1));
            Assert.That(respostas.Select(resposta => (int)resposta.StatusCode), Has.All.LessThan(500));
        });
    }

    [Test]
    public async Task ReenviarConfirmacao_DeContaJaConfirmada_NaoEnviaNada()
    {
        var email = await NovaContaAsync();
        var link = await LinkDeConfirmacaoAsync(email);
        await ConfirmarAsync(link.Conta, link.Token);

        await PostarDeOutroIpAsync("reenviar-confirmacao", new { email });
        await PostarDeOutroIpAsync("esqueci-a-senha", new { email });

        await ContasApi.CaixaDeEntrada.EsperarAsync(email, EmailRecebido.Redefinicao);
        var recebidos = await ContasApi.CaixaDeEntrada.RecebidosAsync(email);
        Assert.That(recebidos.Select(recebido => recebido.Assunto), Is.EquivalentTo(new[] { EmailRecebido.Confirmacao, EmailRecebido.Redefinicao }));
    }

    [TestCase("")]
    [TestCase("%%%")]
    [TestCase("\u0000")]
    public async Task Confirmar_ComTokenMalformado_Retorna400(string token)
    {
        var link = await LinkDeConfirmacaoAsync(await NovaContaAsync());

        var resposta = await ConfirmarAsync(link.Conta, token);

        Assert.That(resposta.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
    }

    private static Task<HttpResponseMessage> ConfirmarAsync(Guid conta, string token, string senha = SenhaPadrao) =>
        PostarDeOutroIpAsync("confirmar-email", new { conta, token, senha });

    private static async Task<LinkRecebido> LinkDeConfirmacaoAsync(string email) =>
        (await ContasApi.CaixaDeEntrada.EsperarAsync(email, EmailRecebido.Confirmacao)).Link;
}
