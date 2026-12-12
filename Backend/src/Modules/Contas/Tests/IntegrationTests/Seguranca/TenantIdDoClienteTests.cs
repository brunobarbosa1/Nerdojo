using System.Net;
using System.Net.Http.Json;
using Service.Kanban.Study.Modules.Contas.IntegrationTests.SeedWork;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.Net.Http.Headers;

namespace Service.Kanban.Study.Modules.Contas.IntegrationTests.Seguranca;

[TestFixture]
public sealed class TenantIdDoClienteTests : TestBase
{
    [Test]
    public async Task CriarTag_ComTenantIdDeOutraContaNoCorpo_CriaNaContaDoCookie()
    {
        var tokenDaConta = await CadastrarERetornarTokenAsync();
        var tokenDaOutraConta = await CadastrarERetornarTokenAsync();
        var outraContaId = new JsonWebToken(tokenDaOutraConta).Subject;
        using var cliente = NovoCliente(guardarCookies: false);

        var criacao = await cliente.SendAsync(ComToken(
            HttpMethod.Post,
            $"/api/tags?tenantId={outraContaId}",
            tokenDaConta,
            JsonContent.Create(new { nome = "DDD", cor = "azul", tenantId = outraContaId })));

        Assert.That(criacao.StatusCode, Is.EqualTo(HttpStatusCode.Created), await criacao.Content.ReadAsStringAsync());
        var tagId = await criacao.Content.ReadFromJsonAsync<Guid>();
        Assert.Multiple(async () =>
        {
            Assert.That(await IdsDasTagsAsync(cliente, tokenDaConta), Is.EqualTo(new[] { tagId }));
            Assert.That(await IdsDasTagsAsync(cliente, tokenDaOutraConta), Is.Empty);
        });
    }

    [Test]
    public async Task ObterTags_ComTenantIdDeOutraContaNaQuery_RetornaSoAsTagsDaContaDoCookie()
    {
        var tokenDaOutraConta = await CadastrarERetornarTokenAsync();
        var outraContaId = new JsonWebToken(tokenDaOutraConta).Subject;
        using var cliente = NovoCliente(guardarCookies: false);
        var criacao = await cliente.SendAsync(ComToken(
            HttpMethod.Post,
            "/api/tags",
            tokenDaOutraConta,
            JsonContent.Create(new { nome = "DDD", cor = "azul" })));
        Assert.That(criacao.StatusCode, Is.EqualTo(HttpStatusCode.Created), await criacao.Content.ReadAsStringAsync());
        var tokenDaConta = await CadastrarERetornarTokenAsync();

        var resposta = await cliente.SendAsync(ComToken(HttpMethod.Get, $"/api/tags?tenantId={outraContaId}", tokenDaConta));

        Assert.That(resposta.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(await resposta.Content.ReadFromJsonAsync<List<TagLida>>(), Is.Empty);
    }

    private static async Task<IEnumerable<Guid>> IdsDasTagsAsync(HttpClient cliente, string token)
    {
        var resposta = await cliente.SendAsync(ComToken(HttpMethod.Get, "/api/tags", token));
        var tags = await resposta.Content.ReadFromJsonAsync<List<TagLida>>() ?? [];
        return tags.Select(tag => tag.Id);
    }

    private static HttpRequestMessage ComToken(HttpMethod metodo, string rota, string token, HttpContent? conteudo = null)
    {
        var requisicao = new HttpRequestMessage(metodo, rota) { Content = conteudo };
        requisicao.Headers.Add(HeaderNames.Cookie, $"{NomeDoCookie}={token}");
        return requisicao;
    }

    private sealed record TagLida(Guid Id);
}
