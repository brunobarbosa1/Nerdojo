using System.Net;
using System.Text;
using System.Text.Json.Nodes;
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
            Assert.That(resposta.Content.Headers.ContentType?.MediaType, Is.EqualTo("application/problem+json"));
            Assert.That(JsonNode.Parse(texto)!["errors"], Is.InstanceOf<JsonObject>());
            Assert.That(texto, Does.Not.Contain("System."));
            Assert.That(texto, Does.Not.Contain("Service.Kanban"));
            Assert.That(texto, Does.Not.Contain("Request"));
        });
    }

    [TestCase("PUT", "/api/v1/tags/9b2f5a7e-3c1d-4e8f-a6b0-1d2c3e4f5a6b", "{}")]
    [TestCase("PUT", "/api/v1/tags/9b2f5a7e-3c1d-4e8f-a6b0-1d2c3e4f5a6b", "{\"nome\":null,\"cor\":null}")]
    [TestCase("PUT", "/api/v1/cartoes/9b2f5a7e-3c1d-4e8f-a6b0-1d2c3e4f5a6b", "{}")]
    [TestCase("PUT", "/api/v1/cartoes/9b2f5a7e-3c1d-4e8f-a6b0-1d2c3e4f5a6b", "{\"titulo\":null,\"tagIds\":null}")]
    [TestCase("POST", "/api/v1/cartoes/9b2f5a7e-3c1d-4e8f-a6b0-1d2c3e4f5a6b/mover", "{}")]
    [TestCase("POST", "/api/v1/cartoes/9b2f5a7e-3c1d-4e8f-a6b0-1d2c3e4f5a6b/mover", "{\"coluna\":null}")]
    [TestCase("POST", "/api/v1/cartoes/9b2f5a7e-3c1d-4e8f-a6b0-1d2c3e4f5a6b/mover", "{\"coluna\":\"7\"}")]
    [TestCase("POST", "/api/v1/cartoes/9b2f5a7e-3c1d-4e8f-a6b0-1d2c3e4f5a6b/mover", "{\"coluna\":\"Dominei\",\"antesDeCartaoId\":\"00000000-0000-0000-0000-000000000000\"}")]
    public async Task RotaComId_ComCamposNulosAusentesOuForaDaLista_Retorna400(string metodo, string rota, string corpo)
    {
        var token = await CadastrarERetornarTokenAsync();
        using var cliente = NovoCliente(guardarCookies: false);

        var resposta = await cliente.SendAsync(ComToken(
            new HttpMethod(metodo),
            rota,
            token,
            new StringContent(corpo, Encoding.UTF8, "application/json")));

        Assert.That(resposta.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), await resposta.Content.ReadAsStringAsync());
    }
}
