using System.Net;
using System.Net.Http.Json;
using Dapper;
using Npgsql;
using Service.Kanban.Study.Modules.Contas.IntegrationTests.SeedWork;

namespace Service.Kanban.Study.Modules.Contas.IntegrationTests.Seguranca;

[TestFixture]
public sealed class CartoesPelaApiTests : TestBase
{
    [TestCase("PUT")]
    [TestCase("DELETE")]
    [TestCase("MOVER")]
    public async Task AlterarCartao_DeOutraConta_Retorna404IgualAoDeCartaoInexistenteENaoAltera(string metodo)
    {
        var tokenDaDona = await CadastrarERetornarTokenAsync();
        var tokenDeOutraConta = await CadastrarERetornarTokenAsync();
        using var cliente = NovoCliente(guardarCookies: false);
        var cartaoId = await CriarCartaoAsync(cliente, tokenDaDona, "Estudar DDD");
        var cartaoInexistente = Guid.NewGuid();

        var respostaDeOutraConta = await cliente.SendAsync(Alteracao(metodo, cartaoId, tokenDeOutraConta));
        var respostaDeCartaoInexistente = await cliente.SendAsync(Alteracao(metodo, cartaoInexistente, tokenDeOutraConta));

        var corpoDeOutraConta = await CorpoComIdTrocadoAsync(respostaDeOutraConta, cartaoId);
        var corpoDeCartaoInexistente = await CorpoComIdTrocadoAsync(respostaDeCartaoInexistente, cartaoInexistente);
        var cartaoNoBanco = await NoBancoAsync<string?>("SELECT titulo || '/' || coluna FROM quadro.cartoes WHERE id = @Id", new { Id = cartaoId });
        Assert.Multiple(() =>
        {
            Assert.That(respostaDeOutraConta.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
            Assert.That(respostaDeCartaoInexistente.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
            Assert.That(corpoDeOutraConta, Is.EqualTo(corpoDeCartaoInexistente));
            Assert.That(cartaoNoBanco, Is.EqualTo("Estudar DDD/QueroAprender"));
        });
    }

    [TestCase(true)]
    [TestCase(false)]
    public async Task MoverCartao_ComVizinhoDeOutraConta_Retorna404IgualAoDeVizinhoInexistente(bool antesDoVizinho)
    {
        var tokenDaDona = await CadastrarERetornarTokenAsync();
        var token = await CadastrarERetornarTokenAsync();
        using var cliente = NovoCliente(guardarCookies: false);
        var vizinhoDeOutraConta = await CriarCartaoAsync(cliente, tokenDaDona, "De outra conta");
        var vizinhoInexistente = Guid.NewGuid();
        var cartaoId = await CriarCartaoAsync(cliente, token, "Estudar DDD");

        var respostaDeOutraConta = await cliente.SendAsync(MovimentoAoLadoDe(vizinhoDeOutraConta));
        var respostaDeInexistente = await cliente.SendAsync(MovimentoAoLadoDe(vizinhoInexistente));

        var corpoDeOutraConta = await CorpoComIdTrocadoAsync(respostaDeOutraConta, vizinhoDeOutraConta);
        var corpoDeInexistente = await CorpoComIdTrocadoAsync(respostaDeInexistente, vizinhoInexistente);
        Assert.Multiple(() =>
        {
            Assert.That(respostaDeOutraConta.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
            Assert.That(respostaDeInexistente.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
            Assert.That(corpoDeOutraConta, Is.EqualTo(corpoDeInexistente));
        });

        HttpRequestMessage MovimentoAoLadoDe(Guid vizinho) =>
            Movimento(cartaoId, token, antesDoVizinho ? vizinho : null, antesDoVizinho ? null : vizinho);
    }

    [TestCase("POST")]
    [TestCase("PUT")]
    public async Task GravarCartao_ComTagDeOutraConta_Retorna404IgualAoDeTagInexistenteENaoGrava(string metodo)
    {
        var tokenDaDona = await CadastrarERetornarTokenAsync();
        var token = await CadastrarERetornarTokenAsync();
        using var cliente = NovoCliente(guardarCookies: false);
        var tagDeOutraConta = await CriarTagAsync(cliente, tokenDaDona, "DDD");
        var tagInexistente = Guid.NewGuid();
        var cartaoId = await CriarCartaoAsync(cliente, token, "Estudar CQRS");

        var respostaComTagDeOutraConta = await cliente.SendAsync(Gravacao(metodo, cartaoId, token, tagDeOutraConta));
        var respostaComTagInexistente = await cliente.SendAsync(Gravacao(metodo, cartaoId, token, tagInexistente));

        var corpoComTagDeOutraConta = await CorpoComIdTrocadoAsync(respostaComTagDeOutraConta, tagDeOutraConta);
        var corpoComTagInexistente = await CorpoComIdTrocadoAsync(respostaComTagInexistente, tagInexistente);
        var cartoesComATag = await NoBancoAsync<int>(
            "SELECT count(*) FROM quadro.cartoes WHERE tag_ids @> ARRAY[@TagId]",
            new { TagId = tagDeOutraConta });
        Assert.Multiple(() =>
        {
            Assert.That(respostaComTagDeOutraConta.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
            Assert.That(respostaComTagInexistente.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
            Assert.That(corpoComTagDeOutraConta, Is.EqualTo(corpoComTagInexistente));
            Assert.That(cartoesComATag, Is.Zero);
        });
    }

    [TestCase("linha\nfalsa")]
    [TestCase("nulo\u0000")]
    [TestCase("tab\tulacao")]
    public async Task CriarCartao_ComCaractereDeControleNoTitulo_Retorna400(string titulo)
    {
        var token = await CadastrarERetornarTokenAsync();
        using var cliente = NovoCliente(guardarCookies: false);

        var resposta = await cliente.SendAsync(NovoCartao(token, titulo));

        Assert.That(resposta.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), await resposta.Content.ReadAsStringAsync());
    }

    [TestCase(0x00)]
    [TestCase(0x07)]
    [TestCase(0x1b)]
    [TestCase(0x7f)]
    public async Task GravarCartao_ComCaractereDeControleNaDescricao_Retorna400(int codigoDoCaractere)
    {
        var descricao = $"texto{(char)codigoDoCaractere}[31m";
        var token = await CadastrarERetornarTokenAsync();
        using var cliente = NovoCliente(guardarCookies: false);
        var cartaoId = await CriarCartaoAsync(cliente, token, "Estudar DDD");

        var aoCriar = await cliente.SendAsync(NovoCartao(token, "Estudar CQRS", descricao));
        var aoEditar = await cliente.SendAsync(ComToken(
            HttpMethod.Put,
            $"/api/v1/cartoes/{cartaoId}",
            token,
            JsonContent.Create(new { titulo = "Estudar DDD", descricao })));

        Assert.Multiple(() =>
        {
            Assert.That(aoCriar.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(aoEditar.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        });
    }

    [TestCase("0")]
    [TestCase("7")]
    [TestCase("Estudando,Dominei")]
    [TestCase("estudando")]
    [TestCase("Arquivado")]
    [TestCase("")]
    public async Task CriarCartao_ComColunaForaDaLista_Retorna400(string coluna)
    {
        var token = await CadastrarERetornarTokenAsync();
        using var cliente = NovoCliente(guardarCookies: false);

        var resposta = await cliente.SendAsync(ComToken(
            HttpMethod.Post,
            "/api/v1/cartoes",
            token,
            JsonContent.Create(new { titulo = "Estudar DDD", coluna })));

        Assert.That(resposta.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), await resposta.Content.ReadAsStringAsync());
    }

    [Test]
    public async Task CriarCartao_ComMaisDe10Tags_Retorna400SemProcurarAsTags()
    {
        var token = await CadastrarERetornarTokenAsync();
        using var cliente = NovoCliente(guardarCookies: false);
        var onzeTags = Enumerable.Range(1, 11).Select(_ => Guid.NewGuid()).ToArray();

        var resposta = await cliente.SendAsync(NovoCartao(token, "Estudar DDD", tagIds: onzeTags));

        Assert.That(resposta.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), await resposta.Content.ReadAsStringAsync());
    }

    [TestCase("POST")]
    [TestCase("PUT")]
    public async Task GravarCartao_ComTagIdVazio_Retorna400(string metodo)
    {
        var token = await CadastrarERetornarTokenAsync();
        using var cliente = NovoCliente(guardarCookies: false);
        var cartaoId = await CriarCartaoAsync(cliente, token, "Estudar CQRS");

        var resposta = await cliente.SendAsync(Gravacao(metodo, cartaoId, token, Guid.Empty));

        Assert.That(resposta.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), await resposta.Content.ReadAsStringAsync());
    }

    [Test]
    public async Task CriarCartao_ComIdEscolhidoPeloCliente_GeraOProprioId()
    {
        var token = await CadastrarERetornarTokenAsync();
        using var cliente = NovoCliente(guardarCookies: false);
        var idEscolhido = Guid.NewGuid();

        var resposta = await cliente.SendAsync(ComToken(
            HttpMethod.Post,
            "/api/v1/cartoes",
            token,
            JsonContent.Create(new { id = idEscolhido, cartaoId = idEscolhido, titulo = "Estudar DDD" })));

        var idCriado = await resposta.Content.ReadFromJsonAsync<Guid>();
        var cartoesComOIdEscolhido = await NoBancoAsync<int>("SELECT count(*) FROM quadro.cartoes WHERE id = @Id", new { Id = idEscolhido });
        Assert.Multiple(() =>
        {
            Assert.That(resposta.StatusCode, Is.EqualTo(HttpStatusCode.Created));
            Assert.That(idCriado, Is.Not.EqualTo(idEscolhido));
            Assert.That(cartoesComOIdEscolhido, Is.Zero);
        });
    }

    [Test]
    public async Task CriarCartao_EmRajadaNoLimiteDaCota_NaoPassaDe1000NemAfetaOutraConta()
    {
        var token = await CadastrarERetornarTokenAsync();
        var tokenDeOutraConta = await CadastrarERetornarTokenAsync();
        using var cliente = NovoCliente(guardarCookies: false);
        var cartaoId = await CriarCartaoAsync(cliente, token, "Estudar DDD");
        await NoBancoAsync<int>(
            """
            INSERT INTO quadro.cartoes (id, tenant_id, titulo, descricao, coluna, posicao, tag_ids, criado_em, movido_em)
            SELECT gen_random_uuid(), cartao.tenant_id, cartao.titulo, cartao.descricao, cartao.coluna, cartao.posicao, cartao.tag_ids, now(), now()
            FROM quadro.cartoes AS cartao
            CROSS JOIN generate_series(1, 998)
            WHERE cartao.id = @Id
            """,
            new { Id = cartaoId });

        var respostas = await Task.WhenAll(
            Enumerable.Range(1, 20).Select(numero => cliente.SendAsync(NovoCartao(token, $"rajada {numero}"))));
        var deOutraConta = await cliente.SendAsync(NovoCartao(tokenDeOutraConta, "Estudar DDD"));

        var cartoesDaConta = await NoBancoAsync<int>(
            "SELECT count(*) FROM quadro.cartoes WHERE tenant_id = (SELECT tenant_id FROM quadro.cartoes WHERE id = @Id)",
            new { Id = cartaoId });
        Assert.Multiple(() =>
        {
            Assert.That(respostas.Count(resposta => resposta.StatusCode == HttpStatusCode.Created), Is.EqualTo(1));
            Assert.That(respostas.Count(resposta => resposta.StatusCode == HttpStatusCode.Conflict), Is.EqualTo(19));
            Assert.That(cartoesDaConta, Is.EqualTo(1000));
            Assert.That(deOutraConta.StatusCode, Is.EqualTo(HttpStatusCode.Created));
        });
    }

    [Test]
    public async Task MoverCartao_EmRajadaParaOMesmoLugar_NaoRepetePosicao()
    {
        var token = await CadastrarERetornarTokenAsync();
        using var cliente = NovoCliente(guardarCookies: false);
        var cartaoIds = new List<Guid>();
        for (var numero = 1; numero <= 15; numero++)
        {
            cartaoIds.Add(await CriarCartaoAsync(cliente, token, $"corrida {numero}"));
        }

        var respostas = await Task.WhenAll(cartaoIds.Select(cartaoId => cliente.SendAsync(Movimento(cartaoId, token))));

        var posicoesDistintas = await NoBancoAsync<int>(
            "SELECT count(DISTINCT posicao) FROM quadro.cartoes WHERE id = ANY (@Ids) AND coluna = 'Dominei'",
            new { Ids = cartaoIds.ToArray() });
        Assert.Multiple(() =>
        {
            Assert.That(respostas.Select(resposta => resposta.StatusCode), Has.All.EqualTo(HttpStatusCode.NoContent));
            Assert.That(posicoesDistintas, Is.EqualTo(15));
        });
    }

    [TestCase("abc")]
    [TestCase("")]
    [TestCase("' OR 1=1 --")]
    public async Task ObterQuadro_ComTagIdInvalidoNoFiltro_Retorna400(string tagId)
    {
        var token = await CadastrarERetornarTokenAsync();
        using var cliente = NovoCliente(guardarCookies: false);

        var resposta = await cliente.SendAsync(ComToken(
            HttpMethod.Get,
            $"/api/v1/quadro?tagIds={Uri.EscapeDataString(tagId)}",
            token));

        Assert.That(resposta.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), await resposta.Content.ReadAsStringAsync());
    }

    [Test]
    public async Task MoverCartao_ComTenantIdDeOutraContaNoCorpo_MoveNaContaDoCookie()
    {
        var token = await CadastrarERetornarTokenAsync();
        using var cliente = NovoCliente(guardarCookies: false);
        var cartaoId = await CriarCartaoAsync(cliente, token, "Estudar DDD");

        var resposta = await cliente.SendAsync(ComToken(
            HttpMethod.Post,
            $"/api/v1/cartoes/{cartaoId}/mover",
            token,
            JsonContent.Create(new { coluna = "Dominei", tenantId = Guid.NewGuid() })));

        Assert.That(resposta.StatusCode, Is.EqualTo(HttpStatusCode.NoContent), await resposta.Content.ReadAsStringAsync());
    }

    [Test]
    public async Task ExcluirTag_EnquantoUmCartaoEhCriadoComEla_NenhumCartaoFicaComTagExcluida()
    {
        var token = await CadastrarERetornarTokenAsync();
        using var cliente = NovoCliente(guardarCookies: false);
        var tagIds = new List<Guid>();
        var respostasDaExclusao = new List<HttpStatusCode>();
        var respostasDaCriacao = new List<HttpStatusCode>();

        for (var rodada = 1; rodada <= 20; rodada++)
        {
            var tagId = await CriarTagAsync(cliente, token, $"corrida {rodada}");
            tagIds.Add(tagId);
            var respostas = await Task.WhenAll(
                cliente.SendAsync(ComToken(HttpMethod.Delete, $"/api/v1/tags/{tagId}", token)),
                cliente.SendAsync(NovoCartao(token, $"corrida {rodada}", tagIds: [tagId])));
            respostasDaExclusao.Add(respostas[0].StatusCode);
            respostasDaCriacao.Add(respostas[1].StatusCode);
        }

        var cartoesComTagExcluida = await NoBancoAsync<int>(
            "SELECT count(*) FROM quadro.cartoes WHERE tag_ids && @TagIds",
            new { TagIds = tagIds.ToArray() });
        Assert.Multiple(() =>
        {
            Assert.That(respostasDaExclusao, Has.All.EqualTo(HttpStatusCode.NoContent));
            Assert.That(respostasDaCriacao, Has.All.AnyOf(HttpStatusCode.Created, HttpStatusCode.NotFound));
            Assert.That(cartoesComTagExcluida, Is.Zero);
        });
    }

    private static HttpRequestMessage NovoCartao(string token, string titulo, string? descricao = null, Guid[]? tagIds = null) =>
        ComToken(HttpMethod.Post, "/api/v1/cartoes", token, JsonContent.Create(new { titulo, descricao, tagIds }));

    private static async Task<Guid> CriarCartaoAsync(HttpClient cliente, string token, string titulo)
    {
        var resposta = await cliente.SendAsync(NovoCartao(token, titulo));
        Assert.That(resposta.StatusCode, Is.EqualTo(HttpStatusCode.Created), await resposta.Content.ReadAsStringAsync());
        return await resposta.Content.ReadFromJsonAsync<Guid>();
    }

    private static async Task<Guid> CriarTagAsync(HttpClient cliente, string token, string nome)
    {
        var resposta = await cliente.SendAsync(ComToken(HttpMethod.Post, "/api/v1/tags", token, JsonContent.Create(new { nome, cor = "azul" })));
        Assert.That(resposta.StatusCode, Is.EqualTo(HttpStatusCode.Created), await resposta.Content.ReadAsStringAsync());
        return await resposta.Content.ReadFromJsonAsync<Guid>();
    }

    private static HttpRequestMessage Alteracao(string metodo, Guid cartaoId, string token) =>
        metodo switch
        {
            "PUT" => ComToken(HttpMethod.Put, $"/api/v1/cartoes/{cartaoId}", token, JsonContent.Create(new { titulo = "Invadido" })),
            "MOVER" => Movimento(cartaoId, token),
            _ => ComToken(HttpMethod.Delete, $"/api/v1/cartoes/{cartaoId}", token),
        };

    private static HttpRequestMessage Movimento(Guid cartaoId, string token, Guid? antesDeCartaoId = null, Guid? depoisDeCartaoId = null) =>
        ComToken(
            HttpMethod.Post,
            $"/api/v1/cartoes/{cartaoId}/mover",
            token,
            JsonContent.Create(new { coluna = "Dominei", antesDeCartaoId, depoisDeCartaoId }));

    private static HttpRequestMessage Gravacao(string metodo, Guid cartaoId, string token, Guid tagId) =>
        metodo == "PUT"
            ? ComToken(HttpMethod.Put, $"/api/v1/cartoes/{cartaoId}", token, JsonContent.Create(new { titulo = "Estudar CQRS", tagIds = new[] { tagId } }))
            : NovoCartao(token, "Estudar CQRS", tagIds: [tagId]);

    private static async Task<T?> NoBancoAsync<T>(string sql, object parametros)
    {
        await using var conexao = new NpgsqlConnection(ContasApi.Database.ConnectionString);
        return await conexao.ExecuteScalarAsync<T>(sql, parametros);
    }
}
