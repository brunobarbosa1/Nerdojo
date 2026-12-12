using System.Net;
using System.Net.Http.Json;
using Dapper;
using Npgsql;
using Service.Kanban.Study.Modules.Contas.IntegrationTests.SeedWork;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Service.Kanban.Study.Modules.Contas.IntegrationTests.Seguranca;

[TestFixture]
public sealed class LeiturasPorContaTests : TestBase
{
    private const int LeiturasAoMesmoTempo = 4;
    private const int LeiturasEmEspera = 20;

    [Test]
    public async Task ObterQuadro_EmRajadaDeUmaContaCheia_OutraContaContinuaLendoEGravandoSemErro()
    {
        var token = await CadastrarERetornarTokenAsync();
        var tokenDeOutraConta = await CadastrarERetornarTokenAsync();
        await EncherContaAsync(token);
        using var cliente = NovoCliente(guardarCookies: false);

        var rajada = Enumerable.Range(1, 300).Select(_ => StatusAsync(cliente, HttpMethod.Get, "/api/v1/quadro", token)).ToList();
        var deOutraConta = new List<HttpStatusCode>();
        for (var numero = 1; numero <= 30; numero++)
        {
            deOutraConta.Add(await StatusAsync(cliente, HttpMethod.Get, "/api/v1/quadro", tokenDeOutraConta));
            deOutraConta.Add(await StatusAsync(cliente, HttpMethod.Post, "/api/v1/cartoes", tokenDeOutraConta, new { titulo = $"cartão {numero}" }));
        }

        var respostas = await Task.WhenAll(rajada);
        Assert.Multiple(() =>
        {
            Assert.That(deOutraConta, Has.All.AnyOf(HttpStatusCode.OK, HttpStatusCode.Created));
            Assert.That(respostas, Has.All.AnyOf(HttpStatusCode.OK, HttpStatusCode.TooManyRequests));
            Assert.That(respostas, Has.Some.EqualTo(HttpStatusCode.TooManyRequests));
        });
    }

    [Test]
    public async Task ObterQuadro_ComLeitoresLentos_SeguraAsVagasDaContaAteOFimDaRespostaENaoAfetaOutraConta()
    {
        using var factory = new ApiFactory(ContasApi.Database.ConnectionString, ApiFactory.ChaveDeAssinatura, iniciaOsModulos: false);
        factory.UseKestrel(0);
        factory.StartServer();
        using var cliente = factory.CreateClient();
        var token = await CadastrarERetornarTokenAsync();
        var tokenDeOutraConta = await CadastrarERetornarTokenAsync();
        await EncherContaAsync(token);
        var leitoresLentos = new List<HttpResponseMessage>();
        for (var leitor = 1; leitor <= LeiturasAoMesmoTempo; leitor++)
        {
            leitoresLentos.Add(await cliente.SendAsync(ComToken(HttpMethod.Get, "/api/v1/quadro", token), HttpCompletionOption.ResponseHeadersRead));
        }

        var emEspera = Enumerable.Range(1, LeiturasEmEspera + 1)
            .Select(_ => StatusAsync(cliente, HttpMethod.Get, "/api/v1/contas/atual", token))
            .ToList();
        var recusada = await await Task.WhenAny(emEspera);
        var deOutraConta = await StatusAsync(cliente, HttpMethod.Get, "/api/v1/quadro", tokenDeOutraConta);
        var terminaramComAsVagasOcupadas = emEspera.Count(leitura => leitura.IsCompleted);
        leitoresLentos.ForEach(leitor => leitor.Dispose());
        var respostas = await Task.WhenAll(emEspera);

        Assert.Multiple(() =>
        {
            Assert.That(leitoresLentos.Select(leitor => leitor.StatusCode), Has.All.EqualTo(HttpStatusCode.OK));
            Assert.That(recusada, Is.EqualTo(HttpStatusCode.TooManyRequests));
            Assert.That(terminaramComAsVagasOcupadas, Is.EqualTo(1));
            Assert.That(deOutraConta, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(respostas.Count(resposta => resposta == HttpStatusCode.OK), Is.EqualTo(LeiturasEmEspera));
        });
    }

    [Test]
    public async Task Ler_ComOPoolDeConexoesEsgotado_Retorna503ComRetryAfterEOutroModuloSegueNormal()
    {
        const int conexoesDeLeituraDoContas = 10;
        using var cliente = NovoCliente(guardarCookies: false);
        var tokens = new List<string>();
        for (var conta = 1; conta <= conexoesDeLeituraDoContas + 1; conta++)
        {
            tokens.Add(await CadastrarERetornarTokenAsync());
        }

        await using var conexao = new NpgsqlConnection(ContasApi.Database.ConnectionString);
        await conexao.OpenAsync();
        await using var transacao = await conexao.BeginTransactionAsync();
        await conexao.ExecuteAsync("LOCK TABLE contas.contas IN ACCESS EXCLUSIVE MODE", transaction: transacao);

        var leituras = tokens.Select(token => cliente.SendAsync(ComToken(HttpMethod.Get, "/api/v1/contas/atual", token))).ToList();
        var semConexao = await await Task.WhenAny(leituras);
        var doQuadro = await StatusAsync(cliente, HttpMethod.Get, "/api/v1/quadro", tokens[0]);
        await transacao.CommitAsync();
        var respostas = await Task.WhenAll(leituras);

        Assert.Multiple(() =>
        {
            Assert.That(semConexao.StatusCode, Is.EqualTo(HttpStatusCode.ServiceUnavailable));
            Assert.That(semConexao.Headers.RetryAfter?.Delta, Is.GreaterThanOrEqualTo(TimeSpan.FromSeconds(1)));
            Assert.That(semConexao.Content.Headers.ContentType?.MediaType, Is.EqualTo("application/problem+json"));
            Assert.That(doQuadro, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(respostas.Count(resposta => resposta.StatusCode == HttpStatusCode.OK), Is.EqualTo(conexoesDeLeituraDoContas));
        });
    }

    [Test]
    public async Task Alterar_ComOPoolDeEscritaDoQuadroEsgotado_Retorna503ELoginSegueNormal()
    {
        const int conexoesDeEscritaDoQuadro = 20;
        using var cliente = NovoCliente(guardarCookies: false);
        var tokens = new List<string>();
        for (var conta = 1; conta <= conexoesDeEscritaDoQuadro + 1; conta++)
        {
            tokens.Add(await CadastrarERetornarTokenAsync());
        }

        await using var conexao = new NpgsqlConnection(ContasApi.Database.ConnectionString);
        await conexao.OpenAsync();
        await using var transacao = await conexao.BeginTransactionAsync();
        await conexao.ExecuteAsync("LOCK TABLE quadro.tags IN ACCESS EXCLUSIVE MODE", transaction: transacao);

        var alteracoes = tokens
            .Select(token => cliente.SendAsync(ComToken(HttpMethod.Post, "/api/v1/tags", token, JsonContent.Create(new { nome = "DDD", cor = "azul" }))))
            .ToList();
        var semConexao = await await Task.WhenAny(alteracoes);
        var login = await EntrarAsync(cliente, NovoEmail(), "senha-qualquer-123");
        await transacao.CommitAsync();
        var respostas = await Task.WhenAll(alteracoes);

        Assert.Multiple(() =>
        {
            Assert.That(semConexao.StatusCode, Is.EqualTo(HttpStatusCode.ServiceUnavailable));
            Assert.That(semConexao.Headers.RetryAfter?.Delta, Is.GreaterThanOrEqualTo(TimeSpan.FromSeconds(1)));
            Assert.That(login.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
            Assert.That(respostas.Count(resposta => resposta.StatusCode == HttpStatusCode.Created), Is.EqualTo(conexoesDeEscritaDoQuadro));
        });
    }

    [Test]
    public async Task ObterQuadro_ComLeitoresLentosDeMuitasContas_RespeitaOTetoDaApiELoginSegueNormal()
    {
        const int contas = 2;
        using var factory = new ApiFactory(ContasApi.Database.ConnectionString, ApiFactory.ChaveDeAssinatura, iniciaOsModulos: false, leiturasAoMesmoTempo: contas * LeiturasAoMesmoTempo);
        factory.UseKestrel(0);
        factory.StartServer();
        using var cliente = factory.CreateClient();
        var tokenDeOutraConta = await CadastrarERetornarTokenAsync();
        var leitoresLentos = new List<HttpResponseMessage>();
        for (var conta = 1; conta <= contas; conta++)
        {
            var token = await CadastrarERetornarTokenAsync();
            await EncherContaAsync(token);
            for (var leitor = 1; leitor <= LeiturasAoMesmoTempo; leitor++)
            {
                leitoresLentos.Add(await cliente.SendAsync(ComToken(HttpMethod.Get, "/api/v1/quadro", token), HttpCompletionOption.ResponseHeadersRead));
            }
        }

        using var acimaDoTeto = await cliente.SendAsync(ComToken(HttpMethod.Get, "/api/v1/quadro", tokenDeOutraConta));
        using var login = await EntrarAsync(cliente, NovoEmail(), "senha-qualquer-123");
        var alteracao = await StatusAsync(cliente, HttpMethod.Post, "/api/v1/cartoes", tokenDeOutraConta, new { titulo = "cartão" });
        leitoresLentos.ForEach(leitor => leitor.Dispose());

        await ConferirRecusaPorExcessoAsync(acimaDoTeto);
        Assert.Multiple(() =>
        {
            Assert.That(leitoresLentos.Select(leitor => leitor.StatusCode), Has.All.EqualTo(HttpStatusCode.OK));
            Assert.That(login.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
            Assert.That(alteracao, Is.EqualTo(HttpStatusCode.Created));
        });
        Assert.That(
            () => StatusAsync(cliente, HttpMethod.Get, "/api/v1/quadro", tokenDeOutraConta).GetAwaiter().GetResult(),
            Is.EqualTo(HttpStatusCode.OK).After(5).Seconds.PollEvery(100).MilliSeconds);
    }

    private static async Task<HttpStatusCode> StatusAsync(HttpClient cliente, HttpMethod metodo, string rota, string token, object? corpo = null)
    {
        using var resposta = await cliente.SendAsync(ComToken(metodo, rota, token, corpo is null ? null : JsonContent.Create(corpo)));
        return resposta.StatusCode;
    }

    private static async Task EncherContaAsync(string token)
    {
        await using var conexao = new NpgsqlConnection(ContasApi.Database.ConnectionString);
        await conexao.ExecuteAsync(
            """
            INSERT INTO quadro.cartoes (id, tenant_id, titulo, descricao, coluna, posicao, tag_ids, criado_em, movido_em)
            SELECT gen_random_uuid(), @Conta, 'Estudar ' || numero, repeat('😀', 1000), 'QueroAprender', 'c' || lpad(numero::text, 3, '0'), ARRAY[]::uuid[], now(), now()
            FROM generate_series(1, 1000) AS numero
            """,
            new { Conta = Guid.Parse(new JsonWebToken(token).Subject) });
    }
}
