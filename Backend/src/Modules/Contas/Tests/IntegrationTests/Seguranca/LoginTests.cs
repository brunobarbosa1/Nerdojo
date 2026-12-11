using System.Net;
using System.Text.Json.Nodes;
using Service.Kanban.Study.Modules.Contas.IntegrationTests.SeedWork;
using Microsoft.Net.Http.Headers;

namespace Service.Kanban.Study.Modules.Contas.IntegrationTests.Seguranca;

[TestFixture]
public sealed class LoginTests : TestBase
{
    [Test]
    public async Task Entrar_ComEmailInexistenteOuComSenhaErrada_DevolveAMesmaResposta()
    {
        var email = NovoEmail();
        using var cliente = NovoCliente(guardarCookies: false);
        await CadastrarAsync(cliente, email, "senha-correta-123");

        var emailInexistente = await EntrarAsync(cliente, NovoEmail(), "senha-correta-123");
        var senhaErrada = await EntrarAsync(cliente, email, "senha-errada-1234");

        var corpoDoEmailInexistente = JsonNode.Parse(await emailInexistente.Content.ReadAsStringAsync())!;
        var corpoDaSenhaErrada = JsonNode.Parse(await senhaErrada.Content.ReadAsStringAsync())!;
        Assert.Multiple(() =>
        {
            Assert.That(emailInexistente.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
            Assert.That(senhaErrada.StatusCode, Is.EqualTo(emailInexistente.StatusCode));
            Assert.That(corpoDaSenhaErrada["title"]?.ToString(), Is.EqualTo(corpoDoEmailInexistente["title"]?.ToString()));
            Assert.That(corpoDaSenhaErrada["detail"]?.ToString(), Is.EqualTo(corpoDoEmailInexistente["detail"]?.ToString()));
            Assert.That(corpoDoEmailInexistente["title"]?.ToString(), Is.EqualTo("E-mail ou senha inválidos"));
            Assert.That(emailInexistente.Headers.Contains(HeaderNames.SetCookie), Is.False);
            Assert.That(senhaErrada.Headers.Contains(HeaderNames.SetCookie), Is.False);
        });
    }
}
