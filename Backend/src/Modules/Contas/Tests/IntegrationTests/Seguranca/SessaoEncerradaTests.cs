using System.Net;
using System.Net.Http.Json;
using Service.Kanban.Study.Modules.Contas.IntegrationTests.SeedWork;

namespace Service.Kanban.Study.Modules.Contas.IntegrationTests.Seguranca;

[TestFixture]
public sealed class SessaoEncerradaTests : TestBase
{
    private const string NovaSenha = "outra-senha-456";

    [Test]
    public async Task Sair_EncerraTodasAsSessoesDaConta()
    {
        var conta = await NovaContaConfirmadaAsync();
        using var cliente = NovoCliente(guardarCookies: false);
        var tokenDeUmAparelho = await EntrarERetornarTokenAsync(conta, SenhaPadrao);
        var tokenDeOutroAparelho = await EntrarERetornarTokenAsync(conta, SenhaPadrao);
        var antes = await ObterContaAtualComTokenAsync(cliente, tokenDeOutroAparelho);

        var saida = await cliente.SendAsync(ComToken(HttpMethod.Post, "/api/v1/contas/logout", tokenDeUmAparelho));

        var doMesmoAparelho = await ObterContaAtualComTokenAsync(cliente, tokenDeUmAparelho);
        var doOutroAparelho = await ObterContaAtualComTokenAsync(cliente, tokenDeOutroAparelho);
        Assert.Multiple(() =>
        {
            Assert.That(antes.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(saida.StatusCode, Is.EqualTo(HttpStatusCode.NoContent));
            Assert.That(doMesmoAparelho.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
            Assert.That(doOutroAparelho.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
        });
    }

    [Test]
    public async Task TrocarSenha_EncerraAsOutrasSessoesEMantemADeQuemTrocou()
    {
        var conta = await NovaContaConfirmadaAsync();
        using var cliente = NovoCliente(guardarCookies: false);
        var tokenDeQuemTroca = await EntrarERetornarTokenAsync(conta, SenhaPadrao);
        var tokenDeOutroAparelho = await EntrarERetornarTokenAsync(conta, SenhaPadrao);
        await ObterContaAtualComTokenAsync(cliente, tokenDeOutroAparelho);

        var troca = await TrocarSenhaAsync(cliente, tokenDeQuemTroca, SenhaPadrao, NovaSenha);

        var tokenNovo = CookieDeAcesso(troca)?.Value.ToString();
        var comTokenNovo = await ObterContaAtualComTokenAsync(cliente, tokenNovo!);
        var comTokenAntigo = await ObterContaAtualComTokenAsync(cliente, tokenDeQuemTroca);
        var doOutroAparelho = await ObterContaAtualComTokenAsync(cliente, tokenDeOutroAparelho);
        var loginComSenhaAntiga = await EntrarAsync(cliente, conta, SenhaPadrao);
        var loginComSenhaNova = await EntrarAsync(cliente, conta, NovaSenha);
        Assert.Multiple(() =>
        {
            Assert.That(troca.StatusCode, Is.EqualTo(HttpStatusCode.NoContent));
            Assert.That(comTokenNovo.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(comTokenAntigo.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
            Assert.That(doOutroAparelho.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
            Assert.That(loginComSenhaAntiga.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
            Assert.That(loginComSenhaNova.StatusCode, Is.EqualTo(HttpStatusCode.NoContent));
        });
    }

    [Test]
    public async Task TrocarSenha_ComSenhaAtualErrada_RecusaEMantemASessaoEASenha()
    {
        var conta = await NovaContaConfirmadaAsync();
        using var cliente = NovoCliente(guardarCookies: false);
        var token = await EntrarERetornarTokenAsync(conta, SenhaPadrao);

        var troca = await TrocarSenhaAsync(cliente, token, "senha-atual-errada", NovaSenha);

        var sessao = await ObterContaAtualComTokenAsync(cliente, token);
        var loginComSenhaNova = await EntrarAsync(cliente, conta, NovaSenha);
        Assert.Multiple(() =>
        {
            Assert.That(troca.StatusCode, Is.EqualTo(HttpStatusCode.Conflict));
            Assert.That(CookieDeAcesso(troca), Is.Null);
            Assert.That(sessao.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(loginComSenhaNova.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
        });
    }

    [Test]
    public async Task TrocarSenha_DecimaPrimeiraTentativaNaMesmaHora_Retorna429MesmoDeOutroIp()
    {
        var conta = await NovaContaConfirmadaAsync();
        var token = await EntrarERetornarTokenAsync(conta, SenhaPadrao);
        var respostasPermitidas = new List<HttpStatusCode>();
        for (var tentativa = 1; tentativa <= 10; tentativa++)
        {
            using var cliente = NovoCliente(guardarCookies: false);
            respostasPermitidas.Add((await TrocarSenhaAsync(cliente, token, $"palpite-{tentativa}", NovaSenha)).StatusCode);
        }

        using var outroCliente = NovoCliente(guardarCookies: false);
        var decimaPrimeira = await TrocarSenhaAsync(outroCliente, token, SenhaPadrao, NovaSenha);

        Assert.That(respostasPermitidas, Has.All.EqualTo(HttpStatusCode.Conflict));
        await ConferirRecusaPorExcessoAsync(decimaPrimeira);
    }

    private static Task<HttpResponseMessage> TrocarSenhaAsync(HttpClient cliente, string token, string senhaAtual, string novaSenha) =>
        cliente.SendAsync(ComToken(
            HttpMethod.Post,
            "/api/v1/contas/trocar-senha",
            token,
            JsonContent.Create(new { senhaAtual, novaSenha })));
}
