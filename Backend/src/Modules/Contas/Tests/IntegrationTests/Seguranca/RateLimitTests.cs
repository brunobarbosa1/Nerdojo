using System.Net;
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
            Assert.That(respostasPermitidas, Has.All.EqualTo(HttpStatusCode.Created));
            Assert.That(sexto.StatusCode, Is.EqualTo(HttpStatusCode.TooManyRequests));
        });
    }
}
