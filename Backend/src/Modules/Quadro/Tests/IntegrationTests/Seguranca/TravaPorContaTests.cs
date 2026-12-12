using Dapper;
using Npgsql;
using Service.Kanban.Study.BuildingBlocks.Domain;
using Service.Kanban.Study.Modules.Quadro.Application.Tags.CriarTag;
using Service.Kanban.Study.Modules.Quadro.Application.Tags.ObterTags;
using Service.Kanban.Study.Modules.Quadro.IntegrationTests.SeedWork;

namespace Service.Kanban.Study.Modules.Quadro.IntegrationTests.Seguranca;

[TestFixture]
public sealed class TravaPorContaTests : TestBase
{
    [Test]
    public async Task CriarTag_EmRajadaNoLimiteDaCotaSemPassarPelaApi_NaoPassaDe100()
    {
        for (var numero = 1; numero <= 99; numero++)
        {
            await QuadroModule.ExecuteCommandAsync(new CriarTagCommand($"tag {numero}", "azul"));
        }

        var criacoes = Enumerable.Range(1, 20)
            .Select(numero => QuadroModule.ExecuteCommandAsync(new CriarTagCommand($"rajada {numero}", "azul")))
            .ToList();
        await Task.WhenAll(criacoes.Select(criacao => criacao.ContinueWith(_ => { }, TaskScheduler.Default)));

        var tags = await QuadroModule.ExecuteQueryAsync(new ObterTagsQuery());
        Assert.Multiple(() =>
        {
            Assert.That(criacoes.Count(criacao => criacao.IsCompletedSuccessfully), Is.EqualTo(1));
            Assert.That(criacoes.Count(criacao => criacao.Exception?.InnerException is BusinessRuleValidationException), Is.EqualTo(19));
            Assert.That(tags, Has.Count.EqualTo(100));
        });
    }

    [Test]
    public async Task Command_ComATravaDaContaOcupada_EsperaEOutraContaNaoEspera()
    {
        var conta = TenantId;
        await using var conexaoComATrava = new NpgsqlConnection(QuadroDatabase.Database.ConnectionString);
        await conexaoComATrava.OpenAsync();
        await using var transacaoComATrava = await conexaoComATrava.BeginTransactionAsync();
        await conexaoComATrava.ExecuteAsync(
            "SELECT pg_advisory_xact_lock(hashtextextended(@Chave, 0))",
            new { Chave = $"quadro:{conta}" },
            transacaoComATrava);

        var daConta = QuadroModule.ExecuteCommandAsync(new CriarTagCommand("DDD", "azul"));
        var esperouATrava = await AlguemEsperaATravaAsync(conta);
        SwitchToTenant(Guid.NewGuid());
        await QuadroModule.ExecuteCommandAsync(new CriarTagCommand("DDD", "azul"));
        var terminouComATravaOcupada = daConta.IsCompleted;
        await transacaoComATrava.CommitAsync();
        await daConta;

        SwitchToTenant(conta);
        var tagsDaConta = await QuadroModule.ExecuteQueryAsync(new ObterTagsQuery());
        Assert.Multiple(() =>
        {
            Assert.That(esperouATrava, Is.True, "O command da conta não ficou esperando a trava dela no banco.");
            Assert.That(terminouComATravaOcupada, Is.False);
            Assert.That(tagsDaConta, Has.Count.EqualTo(1));
        });
    }

    private static async Task<bool> AlguemEsperaATravaAsync(Guid conta)
    {
        var limite = DateTime.UtcNow.AddSeconds(10);
        await using var conexao = new NpgsqlConnection(QuadroDatabase.Database.ConnectionString);
        while (DateTime.UtcNow < limite)
        {
            var esperando = await conexao.ExecuteScalarAsync<int>(
                """
                SELECT count(*)
                FROM pg_locks
                WHERE locktype = 'advisory'
                  AND NOT granted
                  AND ((classid::bigint << 32) | objid::bigint) = hashtextextended(@Chave, 0)
                """,
                new { Chave = $"quadro:{conta}" });
            if (esperando > 0)
            {
                return true;
            }

            await Task.Delay(TimeSpan.FromMilliseconds(25));
        }

        return false;
    }
}
