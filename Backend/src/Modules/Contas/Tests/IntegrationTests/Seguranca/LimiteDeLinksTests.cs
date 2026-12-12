using System.Net;
using Service.Kanban.Study.Modules.Contas.IntegrationTests.SeedWork;

namespace Service.Kanban.Study.Modules.Contas.IntegrationTests.Seguranca;

[TestFixture]
public sealed class LimiteDeLinksTests : TestBase
{
    [TestCase("cadastro", true)]
    [TestCase("cadastro", false)]
    [TestCase("esqueci-a-senha", true)]
    [TestCase("esqueci-a-senha", false)]
    [TestCase("reenviar-confirmacao", true)]
    [TestCase("reenviar-confirmacao", false)]
    public async Task PedirLink_QuartaVezNaMesmaHoraParaOMesmoEmail_Retorna429MesmoDeOutroIp(string acao, bool comConta)
    {
        var email = NovoEmail();
        if (comConta)
        {
            await PostarDeOutroIpAsync("cadastro", Corpo(email));
        }

        var permitidas = new List<HttpStatusCode>();
        for (var pedido = comConta && acao == "cadastro" ? 2 : 1; pedido <= 3; pedido++)
        {
            permitidas.Add((await PostarDeOutroIpAsync(acao, Corpo(email))).StatusCode);
        }

        var quarta = await PostarDeOutroIpAsync(acao, Corpo($" {email.ToUpperInvariant()} "));

        Assert.That(permitidas, Has.All.EqualTo(HttpStatusCode.Accepted));
        await ConferirRecusaPorExcessoAsync(quarta);
    }

    [Test]
    public async Task PedirLink_DecimoPrimeiroPedidoNaMesmaHoraDoMesmoIp_Retorna429()
    {
        using var cliente = NovoCliente(guardarCookies: false);
        var permitidas = new List<HttpStatusCode>();
        for (var pedido = 1; pedido <= 10; pedido++)
        {
            var acao = pedido % 2 == 0 ? "esqueci-a-senha" : "reenviar-confirmacao";
            permitidas.Add((await PostarAsync(cliente, acao, new { email = NovoEmail() })).StatusCode);
        }

        var decimoPrimeiro = await PostarAsync(cliente, "esqueci-a-senha", new { email = NovoEmail() });

        Assert.That(permitidas, Has.All.EqualTo(HttpStatusCode.Accepted));
        await ConferirRecusaPorExcessoAsync(decimoPrimeiro);
    }

    [TestCase("confirmar-email")]
    [TestCase("redefinir-senha")]
    public async Task UsarLink_DecimaPrimeiraTentativaNaMesmaHoraParaAMesmaConta_Retorna429MesmoDeOutroIp(string acao)
    {
        var conta = Guid.NewGuid();
        var corpo = new { conta, token = "palpite", senha = SenhaPadrao, novaSenha = SenhaPadrao };
        var permitidas = new List<HttpStatusCode>();
        for (var tentativa = 1; tentativa <= 10; tentativa++)
        {
            permitidas.Add((await PostarDeOutroIpAsync(acao, corpo)).StatusCode);
        }

        var decimaPrimeira = await PostarDeOutroIpAsync(acao, corpo);

        Assert.That(permitidas, Has.All.EqualTo(HttpStatusCode.BadRequest));
        await ConferirRecusaPorExcessoAsync(decimaPrimeira);
    }

    [TestCase("confirmar-email")]
    [TestCase("redefinir-senha")]
    public async Task UsarLink_DecimaPrimeiraTentativaNoMesmoMinutoDoMesmoIp_Retorna429(string acao)
    {
        using var cliente = NovoCliente(guardarCookies: false);
        var permitidas = new List<HttpStatusCode>();
        for (var tentativa = 1; tentativa <= 10; tentativa++)
        {
            permitidas.Add((await PostarAsync(cliente, acao, Palpite())).StatusCode);
        }

        var decimaPrimeira = await PostarAsync(cliente, acao, Palpite());

        Assert.That(permitidas, Has.All.EqualTo(HttpStatusCode.BadRequest));
        await ConferirRecusaPorExcessoAsync(decimaPrimeira);
    }

    private static object Corpo(string email) => new { nome = "Pessoa de Teste", email, senha = SenhaPadrao };

    private static object Palpite() =>
        new { conta = Guid.NewGuid(), token = "palpite", senha = SenhaPadrao, novaSenha = SenhaPadrao };
}
