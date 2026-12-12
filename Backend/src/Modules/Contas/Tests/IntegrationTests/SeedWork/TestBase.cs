using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Nodes;
using Dapper;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Net.Http.Headers;
using Npgsql;

namespace Service.Kanban.Study.Modules.Contas.IntegrationTests.SeedWork;

public abstract class TestBase
{
    public const string NomeDoCookie = "__Host-access_token";

    public const string SenhaPadrao = "senha-forte-123";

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

    protected static Task<HttpResponseMessage> CadastrarAsync(HttpClient cliente, string email, string senha = SenhaPadrao) =>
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

    protected static async Task<string> CadastrarERetornarTokenAsync() =>
        await EntrarERetornarTokenAsync(await NovaContaConfirmadaAsync(), SenhaPadrao);

    protected static async Task<string> NovaContaConfirmadaAsync(string senha = SenhaPadrao)
    {
        var email = await NovaContaAsync(senha);
        await using var conexao = new NpgsqlConnection(ContasApi.Database.ConnectionString);
        var confirmadas = await conexao.ExecuteAsync(
            "UPDATE contas.credenciais SET email_confirmed = true WHERE normalized_email = @Email",
            new { Email = email });
        Assert.That(confirmadas, Is.EqualTo(1));

        return email;
    }

    protected static async Task<string> NovaContaAsync(string senha = SenhaPadrao)
    {
        var email = NovoEmail();
        using var cliente = NovoCliente(guardarCookies: false);
        var resposta = await CadastrarAsync(cliente, email, senha);
        Assert.That(resposta.StatusCode, Is.EqualTo(HttpStatusCode.Accepted), await resposta.Content.ReadAsStringAsync());

        return email;
    }

    protected static Task<HttpResponseMessage> PostarAsync(HttpClient cliente, string acao, object corpo) =>
        cliente.PostAsJsonAsync($"/api/v1/contas/{acao}", corpo);

    protected static async Task<HttpResponseMessage> PostarDeOutroIpAsync(string acao, object corpo)
    {
        using var cliente = NovoCliente(guardarCookies: false);

        return await PostarAsync(cliente, acao, corpo);
    }

    protected static async Task ConferirMesmaRespostaAsync(HttpResponseMessage uma, HttpResponseMessage outra)
    {
        var corpoDeUma = SemTraceId(await uma.Content.ReadAsStringAsync());
        var corpoDeOutra = SemTraceId(await outra.Content.ReadAsStringAsync());
        Assert.Multiple(() =>
        {
            Assert.That(outra.StatusCode, Is.EqualTo(uma.StatusCode));
            Assert.That(corpoDeOutra, Is.EqualTo(corpoDeUma));
            Assert.That(NomesDosCabecalhos(outra), Is.EqualTo(NomesDosCabecalhos(uma)));
        });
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

    private static string SemTraceId(string corpo)
    {
        var json = JsonNode.Parse(corpo)!.AsObject();
        json.Remove("traceId");

        return json.ToJsonString();
    }

    private static List<string> NomesDosCabecalhos(HttpResponseMessage resposta) =>
        resposta.Headers.Concat(resposta.Content.Headers).Select(cabecalho => cabecalho.Key).Order(StringComparer.Ordinal).ToList();
}
