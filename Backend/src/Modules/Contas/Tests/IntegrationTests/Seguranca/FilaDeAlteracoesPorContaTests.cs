using System.Net;
using System.Net.Http.Json;
using Dapper;
using Npgsql;
using Service.Kanban.Study.Modules.Contas.IntegrationTests.SeedWork;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Service.Kanban.Study.Modules.Contas.IntegrationTests.Seguranca;

[TestFixture]
public sealed class FilaDeAlteracoesPorContaTests : TestBase
{
    private const int AlteracoesEnviadas = 110;
    private const int AlteracoesQueEntram = 21;
    private const int AlteracoesRecusadasNaHora = AlteracoesEnviadas - AlteracoesQueEntram;

    [Test]
    public async Task Alterar_Com110RequisicoesDaMesmaContaComATravaOcupada_SoUmaEsperaNoBancoEOutraContaSegueNormal()
    {
        var token = await CadastrarERetornarTokenAsync();
        var emailDeOutraConta = NovoEmail();
        using var cliente = NovoCliente(guardarCookies: false);
        using var clienteDeOutraConta = NovoCliente(guardarCookies: false);
        var tokenDeOutraConta = CookieDeAcesso(await CadastrarAsync(clienteDeOutraConta, emailDeOutraConta))!.Value.ToString();
        await using var trava = await TravaDaConta.SegurarAsync(token);

        var requisicoes = await EncherAFilaAsync(cliente, token, trava, "fila");
        var conexoesEsperandoATrava = await trava.ConexoesEsperandoAsync();
        var cartaoDeOutraConta = await clienteDeOutraConta.SendAsync(NovoCartao(tokenDeOutraConta, "Estudar DDD"));
        var loginDeOutraConta = await EntrarAsync(clienteDeOutraConta, emailDeOutraConta, "senha-forte-123");
        using var clienteNovo = NovoCliente(guardarCookies: false);
        var cadastroNovo = await CadastrarAsync(clienteNovo, NovoEmail());
        await trava.SoltarAsync();
        var respostas = await Task.WhenAll(requisicoes);

        Assert.Multiple(() =>
        {
            Assert.That(conexoesEsperandoATrava, Is.EqualTo(1));
            Assert.That(cartaoDeOutraConta.StatusCode, Is.EqualTo(HttpStatusCode.Created));
            Assert.That(loginDeOutraConta.StatusCode, Is.EqualTo(HttpStatusCode.NoContent));
            Assert.That(cadastroNovo.StatusCode, Is.EqualTo(HttpStatusCode.Created));
            Assert.That(respostas.Count(resposta => resposta.StatusCode == HttpStatusCode.Created), Is.EqualTo(AlteracoesQueEntram));
            Assert.That(respostas.Count(resposta => resposta.StatusCode == HttpStatusCode.TooManyRequests), Is.EqualTo(AlteracoesRecusadasNaHora));
        });
    }

    [Test]
    public async Task Ler_ComAFilaDeAlteracoesDaContaCheia_Retorna200()
    {
        var token = await CadastrarERetornarTokenAsync();
        using var cliente = NovoCliente(guardarCookies: false);
        await using var trava = await TravaDaConta.SegurarAsync(token);
        var requisicoes = await EncherAFilaAsync(cliente, token, trava, "fila");

        var leitura = await cliente.SendAsync(ComToken(HttpMethod.Get, "/api/v1/tags", token));
        var alteracao = await cliente.SendAsync(NovoCartao(token, "acima da fila"));

        await trava.SoltarAsync();
        await Task.WhenAll(requisicoes);
        await ConferirRecusaPorExcessoAsync(alteracao);
        Assert.Multiple(() =>
        {
            Assert.That(leitura.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(alteracao.StatusCode, Is.EqualTo(HttpStatusCode.TooManyRequests));
        });
    }

    [Test]
    public async Task Alterar_ComCookieAdulteradoEFilaDaContaCheia_Retorna401()
    {
        var token = await CadastrarERetornarTokenAsync();
        using var cliente = NovoCliente(guardarCookies: false);
        await using var trava = await TravaDaConta.SegurarAsync(token);
        var requisicoes = await EncherAFilaAsync(cliente, token, trava, "fila");
        var tokenAdulterado = token[..^4] + (token.EndsWith("AAAA", StringComparison.Ordinal) ? "BBBB" : "AAAA");

        var comCookieAdulterado = await cliente.SendAsync(NovoCartao(tokenAdulterado, "cookie adulterado"));
        var semCookie = await cliente.PostAsJsonAsync("/api/v1/cartoes", new { titulo = "sem cookie" });

        await trava.SoltarAsync();
        await Task.WhenAll(requisicoes);
        Assert.Multiple(() =>
        {
            Assert.That(comCookieAdulterado.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
            Assert.That(semCookie.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
        });
    }

    [Test]
    public async Task Alterar_AbandonadaPeloCliente_LiberaAVezDaContaENaoGrava()
    {
        var token = await CadastrarERetornarTokenAsync();
        using var cliente = NovoCliente(guardarCookies: false);
        await using var trava = await TravaDaConta.SegurarAsync(token);
        using var desistencia = new CancellationTokenSource();
        var abandonadas = await EncherAFilaAsync(cliente, token, trava, "abandonada", desistencia.Token);

        await desistencia.CancelAsync();
        await EsperarAsync("as alterações abandonadas saírem da espera", async () =>
            abandonadas.All(requisicao => requisicao.IsCompleted) && await trava.ConexoesEsperandoAsync() == 0);
        var novas = await EncherAFilaAsync(cliente, token, trava, "nova");
        await trava.SoltarAsync();
        var respostas = await Task.WhenAll(novas);

        var cartoesAbandonados = await trava.NoBancoAsync("SELECT count(*) FROM quadro.cartoes WHERE tenant_id = @Conta AND titulo LIKE 'abandonada %'");
        Assert.Multiple(() =>
        {
            Assert.That(respostas.Count(resposta => resposta.StatusCode == HttpStatusCode.Created), Is.EqualTo(AlteracoesQueEntram));
            Assert.That(respostas.Count(resposta => resposta.StatusCode == HttpStatusCode.TooManyRequests), Is.EqualTo(AlteracoesRecusadasNaHora));
            Assert.That(cartoesAbandonados, Is.Zero);
        });
    }

    [Test]
    public async Task Alterar_QueTerminaEmErro_NaoDeixaTravaNemTransacaoAbertaEAContaContinuaAlterando()
    {
        var token = await CadastrarERetornarTokenAsync();
        using var cliente = NovoCliente(guardarCookies: false);
        var tagRepetida = ComToken(HttpMethod.Post, "/api/v1/tags", token, JsonContent.Create(new { nome = "DDD", cor = "azul" }));
        var mesmaTag = ComToken(HttpMethod.Post, "/api/v1/tags", token, JsonContent.Create(new { nome = "DDD", cor = "azul" }));

        var cartaoInexistente = await cliente.SendAsync(ComToken(HttpMethod.Delete, $"/api/v1/cartoes/{Guid.NewGuid()}", token));
        var tagInexistente = await cliente.SendAsync(NovoCartao(token, "Estudar DDD", [Guid.NewGuid()]));
        await cliente.SendAsync(tagRepetida);
        var nomeRepetido = await cliente.SendAsync(mesmaTag);

        await using var conexao = new NpgsqlConnection(ContasApi.Database.ConnectionString);
        var travasDeConta = await conexao.ExecuteScalarAsync<int>("SELECT count(*) FROM pg_locks WHERE locktype = 'advisory'");
        var transacoesAbertas = await conexao.ExecuteScalarAsync<int>(
            "SELECT count(*) FROM pg_stat_activity WHERE datname = current_database() AND pid <> pg_backend_pid() AND state LIKE 'idle in transaction%'");
        var proximaAlteracao = await cliente.SendAsync(NovoCartao(token, "Estudar CQRS"));
        Assert.Multiple(() =>
        {
            Assert.That(cartaoInexistente.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
            Assert.That(tagInexistente.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
            Assert.That(nomeRepetido.StatusCode, Is.EqualTo(HttpStatusCode.Conflict));
            Assert.That(travasDeConta, Is.Zero);
            Assert.That(transacoesAbertas, Is.Zero);
            Assert.That(proximaAlteracao.StatusCode, Is.EqualTo(HttpStatusCode.Created));
        });
    }

    private static HttpRequestMessage NovoCartao(string token, string titulo, Guid[]? tagIds = null) =>
        ComToken(HttpMethod.Post, "/api/v1/cartoes", token, JsonContent.Create(new { titulo, tagIds }));

    private static async Task<List<Task<HttpResponseMessage>>> EncherAFilaAsync(
        HttpClient cliente,
        string token,
        TravaDaConta trava,
        string titulo,
        CancellationToken desistencia = default)
    {
        var requisicoes = Enumerable.Range(1, AlteracoesEnviadas)
            .Select(numero => cliente.SendAsync(NovoCartao(token, $"{titulo} {numero}"), desistencia))
            .ToList();

        await EsperarAsync(
            $"{AlteracoesRecusadasNaHora} alterações acima da fila da conta serem recusadas na hora",
            () => Task.FromResult(requisicoes.Count(requisicao => requisicao.IsCompleted) >= AlteracoesRecusadasNaHora));
        await EsperarAsync(
            "uma alteração da conta esperar a trava no banco",
            async () => await trava.ConexoesEsperandoAsync() >= 1);

        return requisicoes;
    }

    private static async Task EsperarAsync(string oQue, Func<Task<bool>> aconteceu)
    {
        var limite = DateTime.UtcNow.AddSeconds(20);
        while (!await aconteceu())
        {
            if (DateTime.UtcNow > limite)
            {
                Assert.Fail($"Não aconteceu em 20 segundos: {oQue}.");
            }

            await Task.Delay(TimeSpan.FromMilliseconds(25));
        }
    }

    private sealed class TravaDaConta : IAsyncDisposable
    {
        private readonly NpgsqlConnection _conexao;
        private readonly NpgsqlTransaction _transacao;
        private readonly Guid _conta;

        private TravaDaConta(NpgsqlConnection conexao, NpgsqlTransaction transacao, Guid conta)
        {
            _conexao = conexao;
            _transacao = transacao;
            _conta = conta;
        }

        private string Chave => $"quadro:{_conta}";

        public static async Task<TravaDaConta> SegurarAsync(string token)
        {
            var conta = Guid.Parse(new JsonWebToken(token).Subject);
            var conexao = new NpgsqlConnection(ContasApi.Database.ConnectionString);
            await conexao.OpenAsync();
            var transacao = await conexao.BeginTransactionAsync();
            var trava = new TravaDaConta(conexao, transacao, conta);
            await conexao.ExecuteAsync("SELECT pg_advisory_xact_lock(hashtextextended(@Chave, 0))", new { trava.Chave }, transacao);
            return trava;
        }

        public Task<int> ConexoesEsperandoAsync() =>
            NoBancoAsync(
                """
                SELECT count(*)
                FROM pg_locks
                WHERE locktype = 'advisory'
                  AND NOT granted
                  AND ((classid::bigint << 32) | objid::bigint) = hashtextextended(@Chave, 0)
                """);

        public async Task<int> NoBancoAsync(string sql)
        {
            await using var conexao = new NpgsqlConnection(ContasApi.Database.ConnectionString);
            return await conexao.ExecuteScalarAsync<int>(sql, new { Chave, Conta = _conta });
        }

        public Task SoltarAsync() => _transacao.CommitAsync();

        public async ValueTask DisposeAsync()
        {
            await _transacao.DisposeAsync();
            await _conexao.DisposeAsync();
        }
    }
}
