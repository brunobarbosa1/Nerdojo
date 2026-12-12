using Service.Kanban.Study.Modules.Contas.IntegrationTests.SeedWork;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Net.Http.Headers;

namespace Service.Kanban.Study.Modules.Contas.IntegrationTests.Seguranca;

[TestFixture]
public sealed class CookieTests : TestBase
{
    [Test]
    public async Task Entrar_DefineCookieDeAcessoHttpOnlySameSiteStrictESecure()
    {
        var email = await NovaContaConfirmadaAsync("senha-do-login-123");
        using var cliente = NovoCliente(guardarCookies: false);

        var resposta = await EntrarAsync(cliente, email, "senha-do-login-123");

        AssertCookieDeAcessoProtegido(CookieDeAcesso(resposta));
    }

    [Test]
    public async Task Entrar_NaoDevolveOTokenNoCorpo()
    {
        var email = await NovaContaConfirmadaAsync();
        using var cliente = NovoCliente(guardarCookies: false);

        var login = await EntrarAsync(cliente, email, SenhaPadrao);

        Assert.That(await login.Content.ReadAsStringAsync(), Does.Not.Contain(CookieDeAcesso(login)!.Value.ToString()));
    }

    [Test]
    public async Task Sair_ApagaOCookieDeAcessoComOsMesmosAtributos()
    {
        var token = await CadastrarERetornarTokenAsync();
        using var cliente = NovoCliente(guardarCookies: false);
        var requisicao = new HttpRequestMessage(HttpMethod.Post, "/api/v1/contas/logout");
        requisicao.Headers.Add(HeaderNames.Cookie, $"{NomeDoCookie}={token}");

        var resposta = await cliente.SendAsync(requisicao);

        var cookie = CookieDeAcesso(resposta);
        Assert.That(cookie, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(cookie!.Value.Length, Is.Zero);
            Assert.That(cookie.Expires, Is.LessThan(DateTimeOffset.UtcNow));
            Assert.That(cookie.HttpOnly, Is.True);
            Assert.That(cookie.SameSite, Is.EqualTo(SameSiteMode.Strict));
            Assert.That(cookie.Secure, Is.True);
            Assert.That(cookie.Path.ToString(), Is.EqualTo("/"));
        });
    }

    [Test]
    public async Task Entrar_EmDevelopment_DefineCookieAccessTokenSemPrefixoHost()
    {
        var email = await NovaContaConfirmadaAsync();
        using var factoryDeDevelopment = new ApiFactory(
            ContasApi.Database.ConnectionString,
            ApiFactory.ChaveDeAssinatura,
            ambiente: "Development",
            iniciaOsModulos: false);
        using var cliente = factoryDeDevelopment.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("http://localhost"),
            HandleCookies = false,
        });

        var resposta = await EntrarAsync(cliente, email, SenhaPadrao);

        var cookie = SetCookieHeaderValue.ParseList(resposta.Headers.GetValues(HeaderNames.SetCookie).ToList()).Single();
        Assert.Multiple(() =>
        {
            Assert.That(cookie.Name.ToString(), Is.EqualTo("access_token"));
            Assert.That(cookie.HttpOnly, Is.True);
            Assert.That(cookie.SameSite, Is.EqualTo(SameSiteMode.Strict));
            Assert.That(cookie.Path.ToString(), Is.EqualTo("/"));
            Assert.That(cookie.Secure, Is.False);
        });
    }

    private static void AssertCookieDeAcessoProtegido(SetCookieHeaderValue? cookie)
    {
        Assert.That(cookie, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(cookie!.Name.ToString(), Is.EqualTo("__Host-access_token"));
            Assert.That(cookie.Domain.HasValue, Is.False);
            Assert.That(cookie.HttpOnly, Is.True);
            Assert.That(cookie.SameSite, Is.EqualTo(SameSiteMode.Strict));
            Assert.That(cookie.Secure, Is.True);
            Assert.That(cookie.Path.ToString(), Is.EqualTo("/"));
            Assert.That(cookie.Value.Length, Is.GreaterThan(0));
        });
    }
}
