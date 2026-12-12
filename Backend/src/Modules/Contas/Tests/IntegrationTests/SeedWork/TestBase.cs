using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Net.Http.Headers;

namespace Service.Kanban.Study.Modules.Contas.IntegrationTests.SeedWork;

public abstract class TestBase
{
    public const string NomeDoCookie = "__Host-access_token";

    private static int _ultimoIp;

    protected static HttpClient NovoCliente(bool guardarCookies = true, string? ip = null)
    {
        var cliente = ContasApi.Factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            HandleCookies = guardarCookies,
            AllowAutoRedirect = false,
        });
        cliente.DefaultRequestHeaders.Add(ApiFactory.CabecalhoDeIpDoCliente, ip ?? NovoIp());
        return cliente;
    }

    protected static string NovoEmail() => $"{Guid.NewGuid():N}@teste.com.br";

    protected static Task<HttpResponseMessage> CadastrarAsync(HttpClient cliente, string email, string senha = "senha-forte-123") =>
        cliente.PostAsJsonAsync("/api/v1/contas/cadastro", new { nome = "Pessoa de Teste", email, senha });

    protected static Task<HttpResponseMessage> EntrarAsync(HttpClient cliente, string email, string senha) =>
        cliente.PostAsJsonAsync("/api/v1/contas/login", new { email, senha });

    protected static SetCookieHeaderValue? CookieDeAcesso(HttpResponseMessage resposta)
    {
        if (!resposta.Headers.TryGetValues(HeaderNames.SetCookie, out var cabecalhos))
        {
            return null;
        }

        return SetCookieHeaderValue.ParseList(cabecalhos.ToList())
            .SingleOrDefault(cookie => cookie.Name.Equals(NomeDoCookie, StringComparison.Ordinal));
    }

    protected static async Task<string> CadastrarERetornarTokenAsync()
    {
        using var cliente = NovoCliente(guardarCookies: false);
        var resposta = await CadastrarAsync(cliente, NovoEmail());
        Assert.That(resposta.IsSuccessStatusCode, Is.True, await resposta.Content.ReadAsStringAsync());
        return CookieDeAcesso(resposta)?.Value.ToString() ?? throw new InvalidOperationException("O cadastro não devolveu o cookie de acesso.");
    }

    protected static async Task<string> EntrarERetornarTokenAsync(string email, string senha)
    {
        using var cliente = NovoCliente(guardarCookies: false);
        var resposta = await EntrarAsync(cliente, email, senha);
        Assert.That(resposta.IsSuccessStatusCode, Is.True, await resposta.Content.ReadAsStringAsync());
        return CookieDeAcesso(resposta)?.Value.ToString() ?? throw new InvalidOperationException("O login não devolveu o cookie de acesso.");
    }

    protected static HttpRequestMessage ComToken(HttpMethod metodo, string rota, string token, HttpContent? conteudo = null)
    {
        var requisicao = new HttpRequestMessage(metodo, rota) { Content = conteudo };
        requisicao.Headers.Add(HeaderNames.Cookie, $"{NomeDoCookie}={token}");
        return requisicao;
    }

    protected static Task<HttpResponseMessage> ObterContaAtualComTokenAsync(HttpClient cliente, string token)
    {
        var requisicao = new HttpRequestMessage(HttpMethod.Get, "/api/v1/contas/atual");
        requisicao.Headers.Add(HeaderNames.Cookie, $"{NomeDoCookie}={token}");
        return cliente.SendAsync(requisicao);
    }

    protected static async Task<string> CorpoComIdTrocadoAsync(HttpResponseMessage resposta, Guid id)
    {
        var corpo = JsonNode.Parse(await resposta.Content.ReadAsStringAsync())!.AsObject();
        corpo.Remove("traceId");
        return corpo.ToJsonString().Replace(id.ToString(), "{id}", StringComparison.OrdinalIgnoreCase);
    }

    protected static async Task ConferirRecusaPorExcessoAsync(HttpResponseMessage resposta)
    {
        var corpo = await resposta.Content.ReadAsStringAsync();

        Assert.Multiple(() =>
        {
            Assert.That(resposta.StatusCode, Is.EqualTo(HttpStatusCode.TooManyRequests));
            Assert.That(resposta.Content.Headers.ContentType?.MediaType, Is.EqualTo("application/problem+json"));
            Assert.That(resposta.Headers.RetryAfter?.Delta, Is.GreaterThanOrEqualTo(TimeSpan.FromSeconds(1)));
            Assert.That(corpo, Does.Contain("Muitas requisições").Or.Contain("Muitas requisi\\u00E7\\u00F5es"));
        });
    }

    protected static string NovoIp()
    {
        var numero = Interlocked.Increment(ref _ultimoIp);
        return $"10.{(numero >> 16) & 255}.{(numero >> 8) & 255}.{numero & 255}";
    }
}
