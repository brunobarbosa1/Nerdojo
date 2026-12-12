using System.Net;
using System.Text;
using Service.Kanban.Study.Modules.Contas.IntegrationTests.SeedWork;
using Microsoft.Net.Http.Headers;

namespace Service.Kanban.Study.Modules.Contas.IntegrationTests.Seguranca;

[TestFixture]
public sealed class LimiteDeCorpoTests : TestBase
{
    private const int LimiteEmBytes = 64 * 1024;

    private ApiFactory _factoryComKestrel = null!;
    private HttpClient _cliente = null!;

    [OneTimeSetUp]
    public void SubirKestrel()
    {
        _factoryComKestrel = new ApiFactory(ContasApi.Database.ConnectionString, ApiFactory.ChaveDeAssinatura, iniciaOsModulos: false);
        _factoryComKestrel.UseKestrel(0);
        _factoryComKestrel.StartServer();
        _cliente = _factoryComKestrel.CreateClient();
    }

    [OneTimeTearDown]
    public void DerrubarKestrel()
    {
        _cliente.Dispose();
        _factoryComKestrel.Dispose();
    }

    [TestCase("/api/v1/contas/cadastro")]
    [TestCase("/api/v1/contas/login")]
    public async Task RotaAnonima_ComCorpoAcimaDe64KB_Retorna413(string rota)
    {
        var resposta = await _cliente.SendAsync(RequisicaoComCorpo(rota, LimiteEmBytes + 1));

        Assert.That(resposta.StatusCode, Is.EqualTo(HttpStatusCode.RequestEntityTooLarge));
    }

    [TestCase("POST", "/api/v1/tags")]
    [TestCase("PUT", "/api/v1/tags/9b2f5a7e-3c1d-4e8f-a6b0-1d2c3e4f5a6b")]
    [TestCase("POST", "/api/v1/cartoes")]
    [TestCase("PUT", "/api/v1/cartoes/9b2f5a7e-3c1d-4e8f-a6b0-1d2c3e4f5a6b")]
    [TestCase("POST", "/api/v1/cartoes/9b2f5a7e-3c1d-4e8f-a6b0-1d2c3e4f5a6b/mover")]
    public async Task RotaAutenticada_ComCorpoAcimaDe64KB_Retorna413(string metodo, string rota)
    {
        var token = await CadastrarERetornarTokenAsync();
        var requisicao = RequisicaoComCorpo(rota, LimiteEmBytes + 1, token);
        requisicao.Method = new HttpMethod(metodo);

        var resposta = await _cliente.SendAsync(requisicao);

        Assert.That(resposta.StatusCode, Is.EqualTo(HttpStatusCode.RequestEntityTooLarge));
    }

    [Test]
    public async Task RotaAutenticada_ComCorpoChunkedAcimaDe64KB_Retorna413()
    {
        var token = await CadastrarERetornarTokenAsync();
        var requisicao = RequisicaoComCorpo("/api/v1/tags", LimiteEmBytes + 1, token);
        requisicao.Headers.TransferEncodingChunked = true;

        var resposta = await _cliente.SendAsync(requisicao);

        Assert.That(resposta.StatusCode, Is.EqualTo(HttpStatusCode.RequestEntityTooLarge));
    }

    [TestCase("/api/v1/contas/login")]
    public async Task Login_ComCorpoDeExatos64KB_ChegaAoLogin(string rota)
    {
        var resposta = await _cliente.SendAsync(RequisicaoComCorpo(rota, LimiteEmBytes));

        Assert.That(resposta.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized), await resposta.Content.ReadAsStringAsync());
    }

    private static HttpRequestMessage RequisicaoComCorpo(string rota, int tamanhoEmBytes, string? token = null)
    {
        const string inicio = "{\"email\":\"a@b.com\",\"senha\":\"senha-forte-123\",\"nome\":\"";
        const string fim = "\"}";
        var preenchimento = new string('x', tamanhoEmBytes - inicio.Length - fim.Length);
        var requisicao = new HttpRequestMessage(HttpMethod.Post, rota)
        {
            Content = new StringContent(inicio + preenchimento + fim, Encoding.UTF8, "application/json"),
        };
        requisicao.Headers.Add(ApiFactory.CabecalhoDeIpDoCliente, NovoIp());
        if (token is not null)
        {
            requisicao.Headers.Add(HeaderNames.Cookie, $"{NomeDoCookie}={token}");
        }

        return requisicao;
    }
}
