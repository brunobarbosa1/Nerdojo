using System.Net;
using System.Net.Http.Json;
using Dapper;
using Npgsql;
using Service.Kanban.Study.Modules.Contas.IntegrationTests.SeedWork;
using Microsoft.IdentityModel.JsonWebTokens;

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
            $"/api/v1/tags?tenantId={outraContaId}",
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
    public async Task CriarCartao_ComTenantIdDeOutraContaNoCorpoENaQuery_CriaNaContaDoCookie()
    {
        var tokenDaConta = await CadastrarERetornarTokenAsync();
        var tokenDaOutraConta = await CadastrarERetornarTokenAsync();
        var contaId = Guid.Parse(new JsonWebToken(tokenDaConta).Subject);
        var outraContaId = new JsonWebToken(tokenDaOutraConta).Subject;
        using var cliente = NovoCliente(guardarCookies: false);

        var criacao = await cliente.SendAsync(ComToken(
            HttpMethod.Post,
            $"/api/v1/cartoes?tenantId={outraContaId}",
            tokenDaConta,
            JsonContent.Create(new { titulo = "Estudar DDD", tenantId = outraContaId, contaId = outraContaId })));

        Assert.That(criacao.StatusCode, Is.EqualTo(HttpStatusCode.Created), await criacao.Content.ReadAsStringAsync());
        var cartaoId = await criacao.Content.ReadFromJsonAsync<Guid>();
        await using var conexao = new NpgsqlConnection(ContasApi.Database.ConnectionString);
        var contaDoCartao = await conexao.ExecuteScalarAsync<Guid>("SELECT tenant_id FROM quadro.cartoes WHERE id = @Id", new { Id = cartaoId });
        Assert.That(contaDoCartao, Is.EqualTo(contaId));
    }

    [Test]
    public async Task ObterTags_ComTenantIdDeOutraContaNaQuery_RetornaSoAsTagsDaContaDoCookie()
    {
        var tokenDaOutraConta = await CadastrarERetornarTokenAsync();
        var outraContaId = new JsonWebToken(tokenDaOutraConta).Subject;
        using var cliente = NovoCliente(guardarCookies: false);
        var criacao = await cliente.SendAsync(ComToken(
            HttpMethod.Post,
            "/api/v1/tags",
            tokenDaOutraConta,
            JsonContent.Create(new { nome = "DDD", cor = "azul" })));
        Assert.That(criacao.StatusCode, Is.EqualTo(HttpStatusCode.Created), await criacao.Content.ReadAsStringAsync());
        var tokenDaConta = await CadastrarERetornarTokenAsync();

        var resposta = await cliente.SendAsync(ComToken(HttpMethod.Get, $"/api/v1/tags?tenantId={outraContaId}", tokenDaConta));

        Assert.That(resposta.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(await resposta.Content.ReadFromJsonAsync<List<TagLida>>(), Is.Empty);
    }

    [Test]
    public async Task ObterQuadro_ComTenantIdDeOutraContaNaQuery_NaoRetornaCartoesDela()
    {
        var tokenDaOutraConta = await CadastrarERetornarTokenAsync();
        var outraContaId = new JsonWebToken(tokenDaOutraConta).Subject;
        using var cliente = NovoCliente(guardarCookies: false);
        var criacao = await cliente.SendAsync(ComToken(
            HttpMethod.Post,
            "/api/v1/cartoes",
            tokenDaOutraConta,
            JsonContent.Create(new { titulo = "Segredo" })));
        Assert.That(criacao.StatusCode, Is.EqualTo(HttpStatusCode.Created), await criacao.Content.ReadAsStringAsync());
        var tokenDaConta = await CadastrarERetornarTokenAsync();

        var resposta = await cliente.SendAsync(ComToken(HttpMethod.Get, $"/api/v1/quadro?tenantId={outraContaId}", tokenDaConta));

        Assert.That(resposta.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(await resposta.Content.ReadAsStringAsync(), Does.Contain("QueroAprender").And.Not.Contain("Segredo"));
    }

    private static async Task<IEnumerable<Guid>> IdsDasTagsAsync(HttpClient cliente, string token)
    {
        var resposta = await cliente.SendAsync(ComToken(HttpMethod.Get, "/api/v1/tags", token));
        var tags = await resposta.Content.ReadFromJsonAsync<List<TagLida>>() ?? [];
        return tags.Select(tag => tag.Id);
    }

    private sealed record TagLida(Guid Id);
}
