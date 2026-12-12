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
    private const int AlteracoesEmFilaPorConta = 20;

    [Test]
    public async Task Alterar_Com110RequisicoesDaMesmaContaComATravaOcupada_SoUmaEsperaNoBancoEOutraContaSegueNormal()
    {
        var token = await CadastrarERetornarTokenAsync();
        var emailDeOutraConta = NovoEmail();
        using var cliente = NovoCliente(guardarCookies: false);
        using var clienteDeOutraConta = NovoCliente(guardarCookies: false);
        var tokenDeOutraConta = CookieDeAcesso(await CadastrarAsync(clienteDeOutraConta, emailDeOutraConta))!.Value.ToString();
        await using var conexaoComATrava = new NpgsqlConnection(ContasApi.Database.ConnectionString);
        await conexaoComATrava.OpenAsync();
        await using var transacaoComATrava = await conexaoComATrava.BeginTransactionAsync();
        await conexaoComATrava.ExecuteAsync(
            "SELECT pg_advisory_xact_lock(hashtextextended(@Chave, 0))",
            new { Chave = $"quadro:{Guid.Parse(new JsonWebToken(token).Subject)}" },
            transacaoComATrava);

        var requisicoes = Enumerable.Range(1, 110).Select(numero => cliente.SendAsync(NovoCartao(token, $"fila {numero}"))).ToList();
        var recusadasNaHora = 110 - 1 - AlteracoesEmFilaPorConta;
        await EsperarAsync(() => Task.FromResult(requisicoes.Count(requisicao => requisicao.IsCompleted) >= recusadasNaHora));
        await EsperarAsync(async () => await ConexoesEsperandoATravaAsync() >= 1);
        var conexoesEsperandoATrava = await ConexoesEsperandoATravaAsync();
        var cartaoDeOutraConta = await clienteDeOutraConta.SendAsync(NovoCartao(tokenDeOutraConta, "Estudar DDD"));
        var loginDeOutraConta = await EntrarAsync(clienteDeOutraConta, emailDeOutraConta, "senha-forte-123");
        using var clienteNovo = NovoCliente(guardarCookies: false);
        var cadastroNovo = await CadastrarAsync(clienteNovo, NovoEmail());
        await transacaoComATrava.CommitAsync();
        var respostas = await Task.WhenAll(requisicoes);

        Assert.Multiple(() =>
        {
            Assert.That(conexoesEsperandoATrava, Is.EqualTo(1));
            Assert.That(cartaoDeOutraConta.StatusCode, Is.EqualTo(HttpStatusCode.Created));
            Assert.That(loginDeOutraConta.StatusCode, Is.EqualTo(HttpStatusCode.NoContent));
            Assert.That(cadastroNovo.StatusCode, Is.EqualTo(HttpStatusCode.Created));
            Assert.That(respostas.Count(resposta => resposta.StatusCode == HttpStatusCode.Created), Is.EqualTo(1 + AlteracoesEmFilaPorConta));
            Assert.That(respostas.Count(resposta => resposta.StatusCode == HttpStatusCode.TooManyRequests), Is.EqualTo(recusadasNaHora));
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

        var travasDeConta = await NoBancoAsync("SELECT count(*) FROM pg_locks WHERE locktype = 'advisory'");
        var transacoesAbertas = await NoBancoAsync(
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

    private static Task<int> ConexoesEsperandoATravaAsync() =>
        NoBancoAsync("SELECT count(*) FROM pg_locks WHERE locktype = 'advisory' AND NOT granted");

    private static async Task<int> NoBancoAsync(string sql)
    {
        await using var conexao = new NpgsqlConnection(ContasApi.Database.ConnectionString);
        return await conexao.ExecuteScalarAsync<int>(sql);
    }

    private static async Task EsperarAsync(Func<Task<bool>> condicao)
    {
        using var limite = new CancellationTokenSource(TimeSpan.FromSeconds(20));
        while (!await condicao())
        {
            await Task.Delay(TimeSpan.FromMilliseconds(50), limite.Token);
        }
    }
}
