using Service.Kanban.Study.Modules.Contas.IntegrationTests.SeedWork;
using Microsoft.Net.Http.Headers;

namespace Service.Kanban.Study.Modules.Contas.IntegrationTests.Seguranca;

[TestFixture]
public sealed class CookieTests : TestBase
{
    [Test]
    public async Task Cadastrar_DefineCookieDeAcessoHttpOnlySameSiteStrictESecure()
    {
        using var cliente = NovoCliente(guardarCookies: false);

        var resposta = await CadastrarAsync(cliente, NovoEmail());

        AssertCookieDeAcessoProtegido(CookieDeAcesso(resposta));
    }

    [Test]
    public async Task Entrar_DefineCookieDeAcessoHttpOnlySameSiteStrictESecure()
    {
        var email = NovoEmail();
        using var cliente = NovoCliente(guardarCookies: false);
        await CadastrarAsync(cliente, email, "senha-do-login-123");

        var resposta = await EntrarAsync(cliente, email, "senha-do-login-123");

        AssertCookieDeAcessoProtegido(CookieDeAcesso(resposta));
    }

    [Test]
    public async Task CadastrarEEntrar_NaoDevolvemOTokenNoCorpo()
    {
        var email = NovoEmail();
        using var cliente = NovoCliente(guardarCookies: false);

        var cadastro = await CadastrarAsync(cliente, email, "senha-do-corpo-123");
        var login = await EntrarAsync(cliente, email, "senha-do-corpo-123");

        var tokenDoCadastro = CookieDeAcesso(cadastro)!.Value.ToString();
        var tokenDoLogin = CookieDeAcesso(login)!.Value.ToString();
        Assert.Multiple(async () =>
        {
            Assert.That(await cadastro.Content.ReadAsStringAsync(), Does.Not.Contain(tokenDoCadastro));
            Assert.That(await login.Content.ReadAsStringAsync(), Does.Not.Contain(tokenDoLogin));
        });
    }

    [Test]
    public async Task Sair_ApagaOCookieDeAcessoComOsMesmosAtributos()
    {
        var token = await CadastrarERetornarTokenAsync();
        using var cliente = NovoCliente(guardarCookies: false);
        var requisicao = new HttpRequestMessage(HttpMethod.Post, "/api/contas/logout");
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

    private static void AssertCookieDeAcessoProtegido(SetCookieHeaderValue? cookie)
    {
        Assert.That(cookie, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(cookie!.HttpOnly, Is.True);
            Assert.That(cookie.SameSite, Is.EqualTo(SameSiteMode.Strict));
            Assert.That(cookie.Secure, Is.True);
            Assert.That(cookie.Path.ToString(), Is.EqualTo("/"));
            Assert.That(cookie.Value.Length, Is.GreaterThan(0));
        });
    }
}
