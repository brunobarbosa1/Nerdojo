using System.Net;
using System.Text;
using Service.Kanban.Study.Modules.Contas.IntegrationTests.SeedWork;

namespace Service.Kanban.Study.Modules.Contas.IntegrationTests.Seguranca;

[TestFixture]
public sealed class CorpoInvalidoTests : TestBase
{
    [TestCase("/api/v1/contas/cadastro", "[]")]
    [TestCase("/api/v1/contas/cadastro", "{\"nome\":7}")]
    [TestCase("/api/v1/cartoes", "{\"titulo\":\"Estudar DDD\",\"tagIds\":[\"nao-e-guid\"]}")]
    [TestCase("/api/v1/cartoes", "{\"titulo\":\"Estudar DDD\",\"tagIds\":\"nao-e-lista\"}")]
    [TestCase("/api/v1/tags", "{\"nome\":")]
    [TestCase("/api/v1/cartoes", "{\"titulo\":\"surrogate solto \\ud800\"}")]
    [TestCase("/api/v1/contas/cadastro", "{}")]
    [TestCase("/api/v1/contas/cadastro", "null")]
    [TestCase("/api/v1/contas/login", "{}")]
    [TestCase("/api/v1/contas/login", "null")]
    [TestCase("/api/v1/tags", "{}")]
    [TestCase("/api/v1/tags", "null")]
    [TestCase("/api/v1/cartoes", "{}")]
    [TestCase("/api/v1/cartoes", "null")]
    public async Task Rota_ComJsonInvalidoOuSemCampos_Retorna400SemRevelarTiposInternos(string rota, string corpo)
    {
        var token = await CadastrarERetornarTokenAsync();
        using var cliente = NovoCliente(guardarCookies: false);

        var resposta = await cliente.SendAsync(ComToken(
            HttpMethod.Post,
            rota,
            token,
            new StringContent(corpo, Encoding.UTF8, "application/json")));

        var texto = await resposta.Content.ReadAsStringAsync();
        Assert.Multiple(() =>
        {
            Assert.That(resposta.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(texto, Does.Not.Contain("System."));
            Assert.That(texto, Does.Not.Contain("Service.Kanban"));
            Assert.That(texto, Does.Not.Contain("Request"));
        });
    }
}
