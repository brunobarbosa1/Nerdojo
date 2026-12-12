using System.Net;
using System.Net.Http.Json;
using Service.Kanban.Study.Modules.Contas.IntegrationTests.SeedWork;

namespace Service.Kanban.Study.Modules.Contas.IntegrationTests.Seguranca;

[TestFixture]
public sealed class RateLimitTests : TestBase
{
    [Test]
    public async Task Entrar_DecimaPrimeiraTentativaNoMesmoMinutoDoMesmoIp_Retorna429()
    {
        using var cliente = NovoCliente(guardarCookies: false);
        var respostasPermitidas = new List<HttpStatusCode>();
        for (var tentativa = 1; tentativa <= 10; tentativa++)
        {
            respostasPermitidas.Add((await EntrarAsync(cliente, NovoEmail(), "senha-qualquer-123")).StatusCode);
        }

        var decimaPrimeira = await EntrarAsync(cliente, NovoEmail(), "senha-qualquer-123");
        using var clienteDeOutroIp = NovoCliente(guardarCookies: false);
        var tentativaDeOutroIp = await EntrarAsync(clienteDeOutroIp, NovoEmail(), "senha-qualquer-123");

        await ConferirRecusaPorExcessoAsync(decimaPrimeira);
        Assert.Multiple(() =>
        {
            Assert.That(respostasPermitidas, Has.None.EqualTo(HttpStatusCode.TooManyRequests));
            Assert.That(decimaPrimeira.StatusCode, Is.EqualTo(HttpStatusCode.TooManyRequests));
            Assert.That(tentativaDeOutroIp.StatusCode, Is.Not.EqualTo(HttpStatusCode.TooManyRequests));
        });
    }

    [Test]
    public async Task Cadastrar_SextoCadastroNaMesmaHoraDoMesmoIp_Retorna429()
    {
        using var cliente = NovoCliente(guardarCookies: false);
        var respostasPermitidas = new List<HttpStatusCode>();
        for (var cadastro = 1; cadastro <= 5; cadastro++)
        {
            respostasPermitidas.Add((await CadastrarAsync(cliente, NovoEmail())).StatusCode);
        }

        var sexto = await CadastrarAsync(cliente, NovoEmail());

        await ConferirRecusaPorExcessoAsync(sexto);
        Assert.Multiple(() =>
        {
            Assert.That(respostasPermitidas, Has.All.EqualTo(HttpStatusCode.Accepted));
            Assert.That(sexto.StatusCode, Is.EqualTo(HttpStatusCode.TooManyRequests));
        });
    }

    [Test]
    public async Task Entrar_ComXForwardedForVindoDoProxy_LimitaPeloIpDoCliente()
    {
        using var proxy = NovoCliente(guardarCookies: false, ip: ApiFactory.IpDoProxy);
        var ipDoCliente = NovoIp();

        var doMesmoCliente = await EntrarAsync(proxy, 11, _ => $"203.0.113.77, {ipDoCliente}");
        var deOutroCliente = await EntrarAsync(proxy, 1, _ => NovoIp());

        Assert.Multiple(() =>
        {
            Assert.That(doMesmoCliente.Take(10), Has.All.EqualTo(HttpStatusCode.Unauthorized));
            Assert.That(doMesmoCliente[10], Is.EqualTo(HttpStatusCode.TooManyRequests));
            Assert.That(deOutroCliente, Has.All.EqualTo(HttpStatusCode.Unauthorized));
        });
    }

    [Test]
    public async Task Entrar_ComXForwardedForDeForaDoProxy_LimitaPeloIpDaConexao()
    {
        using var cliente = NovoCliente(guardarCookies: false);

        var respostas = await EntrarAsync(cliente, 11, _ => NovoIp());

        Assert.That(respostas[10], Is.EqualTo(HttpStatusCode.TooManyRequests));
    }

    [Test]
    public async Task Entrar_ComIpsDaMesmaRedeIpv6_ContaComoUmClienteSo()
    {
        using var proxy = NovoCliente(guardarCookies: false, ip: ApiFactory.IpDoProxy);

        var daMesmaRede = await EntrarAsync(proxy, 11, tentativa => $"2001:db8:0:1::{tentativa:x}");
        var deOutraRede = await EntrarAsync(proxy, 1, _ => "2001:db8:0:2::1");

        Assert.Multiple(() =>
        {
            Assert.That(daMesmaRede[10], Is.EqualTo(HttpStatusCode.TooManyRequests));
            Assert.That(deOutraRede, Has.All.EqualTo(HttpStatusCode.Unauthorized));
        });
    }

    private static async Task<List<HttpStatusCode>> EntrarAsync(HttpClient cliente, int vezes, Func<int, string> xForwardedFor)
    {
        var respostas = new List<HttpStatusCode>();
        for (var tentativa = 1; tentativa <= vezes; tentativa++)
        {
            using var requisicao = new HttpRequestMessage(HttpMethod.Post, "/api/v1/contas/login")
            {
                Content = JsonContent.Create(new { email = NovoEmail(), senha = "senha-qualquer-123" }),
            };
            requisicao.Headers.Add("X-Forwarded-For", xForwardedFor(tentativa));
            respostas.Add((await cliente.SendAsync(requisicao)).StatusCode);
        }

        return respostas;
    }
}
