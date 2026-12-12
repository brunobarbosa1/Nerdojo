using System.Net;
using System.Net.Http.Json;
using Service.Kanban.Study.Modules.Contas.IntegrationTests.SeedWork;

namespace Service.Kanban.Study.Modules.Contas.IntegrationTests.Seguranca;

[TestFixture]
public sealed class CaracteresDeControleTests : TestBase
{
    [TestCase("Pessoa\nFalsa", "")]
    [TestCase("Pessoa\u0000", "")]
    [TestCase("Pessoa de Teste", "\u0000")]
    public async Task Cadastrar_ComCaractereDeControle_Retorna400(string nome, string sufixoDoEmail)
    {
        using var cliente = NovoCliente(guardarCookies: false);

        var resposta = await cliente.PostAsJsonAsync(
            "/api/v1/contas/cadastro",
            new { nome, email = NovoEmail() + sufixoDoEmail, senha = "senha-forte-123" });

        Assert.That(resposta.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), await resposta.Content.ReadAsStringAsync());
    }

    [Test]
    public async Task Entrar_ComCaractereDeControleNoEmail_Retorna400()
    {
        using var cliente = NovoCliente(guardarCookies: false);

        var resposta = await EntrarAsync(cliente, NovoEmail() + "\u0000", "senha-forte-123");

        Assert.That(resposta.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), await resposta.Content.ReadAsStringAsync());
    }
}
