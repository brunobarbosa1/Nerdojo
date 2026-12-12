using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Nodes;
using Service.Kanban.Study.Modules.Contas.IntegrationTests.SeedWork;

namespace Service.Kanban.Study.Modules.Contas.IntegrationTests.Seguranca;

[TestFixture]
public sealed class TagsPelaApiTests : TestBase
{
    [TestCase("PUT")]
    [TestCase("DELETE")]
    public async Task AlterarTag_DeOutraConta_Retorna404IgualAoDeTagInexistente(string metodo)
    {
        var tokenDaDona = await CadastrarERetornarTokenAsync();
        var tokenDeOutraConta = await CadastrarERetornarTokenAsync();
        using var cliente = NovoCliente(guardarCookies: false);
        var tagId = await CriarTagAsync(cliente, tokenDaDona, "DDD");

        var tagInexistente = Guid.NewGuid();

        var respostaDeOutraConta = await cliente.SendAsync(Alteracao(metodo, tagId, tokenDeOutraConta));
        var respostaDeTagInexistente = await cliente.SendAsync(Alteracao(metodo, tagInexistente, tokenDeOutraConta));

        var corpoDeOutraConta = await CorpoComIdTrocadoAsync(respostaDeOutraConta, tagId);
        var corpoDeTagInexistente = await CorpoComIdTrocadoAsync(respostaDeTagInexistente, tagInexistente);
        var tagsDaDona = await cliente.SendAsync(ComToken(HttpMethod.Get, "/api/v1/tags", tokenDaDona));
        Assert.Multiple(async () =>
        {
            Assert.That(respostaDeOutraConta.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
            Assert.That(respostaDeTagInexistente.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
            Assert.That(corpoDeOutraConta, Is.EqualTo(corpoDeTagInexistente));
            Assert.That(await tagsDaDona.Content.ReadAsStringAsync(), Does.Contain("\"nome\":\"DDD\""));
        });
    }

    [TestCase("linha\nfalsa")]
    [TestCase("nulo\u0000")]
    [TestCase("tab\tulacao")]
    public async Task CriarTag_ComCaractereDeControleNoNome_Retorna400(string nome)
    {
        var token = await CadastrarERetornarTokenAsync();
        using var cliente = NovoCliente(guardarCookies: false);

        var resposta = await cliente.SendAsync(ComToken(HttpMethod.Post, "/api/v1/tags", token, JsonContent.Create(new { nome, cor = "azul" })));

        Assert.That(resposta.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), await resposta.Content.ReadAsStringAsync());
    }

    [Test]
    public async Task CriarTag_AlemDe100NaMesmaConta_Retorna409SemAfetarOutraConta()
    {
        var token = await CadastrarERetornarTokenAsync();
        var tokenDeOutraConta = await CadastrarERetornarTokenAsync();
        using var cliente = NovoCliente(guardarCookies: false);
        for (var numero = 1; numero <= 100; numero++)
        {
            await CriarTagAsync(cliente, token, $"tag {numero}");
        }

        var centesimaPrimeira = await cliente.SendAsync(NovaTag(token, "tag 101"));
        var deOutraConta = await cliente.SendAsync(NovaTag(tokenDeOutraConta, "tag 101"));

        Assert.Multiple(() =>
        {
            Assert.That(centesimaPrimeira.StatusCode, Is.EqualTo(HttpStatusCode.Conflict));
            Assert.That(deOutraConta.StatusCode, Is.EqualTo(HttpStatusCode.Created));
        });
    }

    [Test]
    public async Task CriarTag_EmRajadaNoLimiteDaCota_NaoPassaDe100()
    {
        var token = await CadastrarERetornarTokenAsync();
        using var cliente = NovoCliente(guardarCookies: false);
        for (var numero = 1; numero <= 99; numero++)
        {
            await CriarTagAsync(cliente, token, $"tag {numero}");
        }

        var respostas = await Task.WhenAll(
            Enumerable.Range(1, 20).Select(numero => cliente.SendAsync(NovaTag(token, $"rajada {numero}"))));

        var tags = await cliente.SendAsync(ComToken(HttpMethod.Get, "/api/v1/tags", token));
        var quantidadeDeTags = JsonNode.Parse(await tags.Content.ReadAsStringAsync())!.AsArray().Count;
        Assert.Multiple(() =>
        {
            Assert.That(respostas.Count(resposta => resposta.StatusCode == HttpStatusCode.Created), Is.EqualTo(1));
            Assert.That(respostas.Count(resposta => resposta.StatusCode == HttpStatusCode.Conflict), Is.EqualTo(19));
            Assert.That(quantidadeDeTags, Is.EqualTo(100));
        });
    }

    [Test]
    public async Task CriarTag_DuasVezesAoMesmoTempo_UmaCriaEOutraRetorna409()
    {
        var token = await CadastrarERetornarTokenAsync();
        using var cliente = NovoCliente(guardarCookies: false);
        var resultados = new List<HttpStatusCode[]>();

        for (var rodada = 1; rodada <= 20; rodada++)
        {
            var respostas = await Task.WhenAll(
                cliente.SendAsync(NovaTag(token, $"simultanea {rodada}")),
                cliente.SendAsync(NovaTag(token, $"SIMULTANEA {rodada}")));
            resultados.Add(respostas.Select(resposta => resposta.StatusCode).Order().ToArray());
        }

        Assert.That(resultados, Has.All.EqualTo(new[] { HttpStatusCode.Created, HttpStatusCode.Conflict }));
    }

    private static HttpRequestMessage NovaTag(string token, string nome) =>
        ComToken(HttpMethod.Post, "/api/v1/tags", token, JsonContent.Create(new { nome, cor = "azul" }));

    private static async Task<Guid> CriarTagAsync(HttpClient cliente, string token, string nome)
    {
        var resposta = await cliente.SendAsync(ComToken(HttpMethod.Post, "/api/v1/tags", token, JsonContent.Create(new { nome, cor = "azul" })));
        Assert.That(resposta.StatusCode, Is.EqualTo(HttpStatusCode.Created), await resposta.Content.ReadAsStringAsync());
        return await resposta.Content.ReadFromJsonAsync<Guid>();
    }

    private static HttpRequestMessage Alteracao(string metodo, Guid tagId, string token) =>
        metodo == "PUT"
            ? ComToken(HttpMethod.Put, $"/api/v1/tags/{tagId}", token, JsonContent.Create(new { nome = "Invadida", cor = "vermelho" }))
            : ComToken(HttpMethod.Delete, $"/api/v1/tags/{tagId}", token);

    private static async Task<string> CorpoComIdTrocadoAsync(HttpResponseMessage resposta, Guid tagId)
    {
        var corpo = JsonNode.Parse(await resposta.Content.ReadAsStringAsync())!.AsObject();
        corpo.Remove("traceId");
        return corpo.ToJsonString().Replace(tagId.ToString(), "{id}", StringComparison.OrdinalIgnoreCase);
    }
}
