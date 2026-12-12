using System.Buffers.Binary;
using System.Net;
using Dapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Npgsql;
using Service.Kanban.Study.Modules.Contas.IntegrationTests.SeedWork;

namespace Service.Kanban.Study.Modules.Contas.IntegrationTests.Seguranca;

[TestFixture]
public sealed class HashDaSenhaTests : TestBase
{
    private const int IteracoesMinimas = 220_000;

    private const int IteracoesAntigas = 100_000;

    [Test]
    public async Task Cadastrar_GravaOHashComOCustoMinimo()
    {
        var email = await NovaContaAsync();

        Assert.That(IteracoesDe(await LerHashAsync(email)), Is.GreaterThanOrEqualTo(IteracoesMinimas));
    }

    [Test]
    public async Task Entrar_ComHashAntigo_RefazOHashSemDerrubarAsOutrasSessoes()
    {
        var email = await NovaContaConfirmadaAsync();
        var deOutroAparelho = await EntrarERetornarTokenAsync(email, SenhaPadrao);
        using var cliente = NovoCliente(guardarCookies: false);
        Assert.That((await ObterContaAtualComTokenAsync(cliente, deOutroAparelho)).StatusCode, Is.EqualTo(HttpStatusCode.OK));
        await GravarHashAntigoAsync(email);

        var token = await EntrarERetornarTokenAsync(email, SenhaPadrao);

        var iteracoes = IteracoesDe(await LerHashAsync(email));
        var comATokenNova = await ObterContaAtualComTokenAsync(cliente, token);
        var comADoOutroAparelho = await ObterContaAtualComTokenAsync(cliente, deOutroAparelho);
        Assert.Multiple(() =>
        {
            Assert.That(iteracoes, Is.GreaterThanOrEqualTo(IteracoesMinimas));
            Assert.That(comATokenNova.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(comADoOutroAparelho.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        });
        await EntrarERetornarTokenAsync(email, SenhaPadrao);
    }

    [Test]
    public async Task Entrar_ComHashAntigoESenhaErrada_RecusaENaoMexeNoHash()
    {
        var email = await NovaContaConfirmadaAsync();
        var hash = await GravarHashAntigoAsync(email);
        using var cliente = NovoCliente(guardarCookies: false);

        var resposta = await EntrarAsync(cliente, email, "senha-errada-1234");

        Assert.That(resposta.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
        Assert.That(await LerHashAsync(email), Is.EqualTo(hash));
    }

    [Test]
    public async Task Entrar_ComHashAntigoDuranteUmaTrocaDeSenha_NaoRestauraASenhaVelha()
    {
        var email = await NovaContaConfirmadaAsync();
        await GravarHashAntigoAsync(email);
        var hashDaSenhaNova = new PasswordHasher<string>().HashPassword(email, "senha-trocada-123");
        using var cliente = NovoCliente(guardarCookies: false);
        await using var conexao = new NpgsqlConnection(ContasApi.Database.ConnectionString);
        await conexao.OpenAsync();
        await using var troca = await conexao.BeginTransactionAsync();
        await conexao.ExecuteAsync(
            "UPDATE contas.credenciais SET password_hash = @hashDaSenhaNova, concurrency_stamp = 'trocado' WHERE normalized_email = @email",
            new { hashDaSenhaNova, email },
            troca);

        var login = EntrarAsync(cliente, email, SenhaPadrao);
        await EsperarOLoginFicarPresoAsync();
        await troca.CommitAsync();
        var resposta = await login;

        Assert.That(resposta.StatusCode, Is.EqualTo(HttpStatusCode.Conflict));
        Assert.That(CookieDeAcesso(resposta), Is.Null);
        Assert.That(await LerHashAsync(email), Is.EqualTo(hashDaSenhaNova));
    }

    private static async Task EsperarOLoginFicarPresoAsync()
    {
        await using var conexao = new NpgsqlConnection(ContasApi.Database.ConnectionString);
        var limite = DateTime.UtcNow.AddSeconds(10);
        while (await conexao.ExecuteScalarAsync<int>(
            "SELECT count(*) FROM pg_stat_activity WHERE wait_event_type = 'Lock' AND query LIKE '%contas.credenciais%'") == 0)
        {
            Assert.That(DateTime.UtcNow, Is.LessThan(limite), "O login não esperou a troca de senha.");
            await Task.Delay(20);
        }
    }

    private static int IteracoesDe(string hash) => BinaryPrimitives.ReadInt32BigEndian(Convert.FromBase64String(hash).AsSpan(5));

    private static async Task<string> LerHashAsync(string email)
    {
        await using var conexao = new NpgsqlConnection(ContasApi.Database.ConnectionString);

        return await conexao.QuerySingleAsync<string>(
            "SELECT password_hash FROM contas.credenciais WHERE normalized_email = @Email",
            new { Email = email });
    }

    private static async Task<string> GravarHashAntigoAsync(string email)
    {
        var custoAntigo = Options.Create(new PasswordHasherOptions { IterationCount = IteracoesAntigas });
        var hash = new PasswordHasher<string>(custoAntigo).HashPassword(email, SenhaPadrao);
        await using var conexao = new NpgsqlConnection(ContasApi.Database.ConnectionString);
        await conexao.ExecuteAsync(
            "UPDATE contas.credenciais SET password_hash = @Hash WHERE normalized_email = @Email",
            new { Hash = hash, Email = email });

        return hash;
    }
}
