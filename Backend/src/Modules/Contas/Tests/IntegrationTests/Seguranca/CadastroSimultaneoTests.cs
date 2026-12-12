using System.Net;
using Dapper;
using Npgsql;
using Service.Kanban.Study.Modules.Contas.IntegrationTests.SeedWork;

namespace Service.Kanban.Study.Modules.Contas.IntegrationTests.Seguranca;

[TestFixture]
public sealed class CadastroSimultaneoTests : TestBase
{
    [Test]
    public async Task Cadastrar_QuandoSoACredencialDoOutroCadastroJaFoiGravada_DaAMesmaResposta()
    {
        var email = NovoEmail();
        using var cliente = NovoCliente(guardarCookies: false);
        using var outroCliente = NovoCliente(guardarCookies: false);
        var primeiro = await CadastrarAsync(cliente, email);
        await using (var conexao = new NpgsqlConnection(ContasApi.Database.ConnectionString))
        {
            await conexao.ExecuteAsync(
                "UPDATE contas.contas SET email = @EmailTrocado WHERE email = @Email",
                new { Email = email, EmailTrocado = NovoEmail() });
        }

        var segundo = await CadastrarAsync(outroCliente, email);

        Assert.That(primeiro.StatusCode, Is.EqualTo(HttpStatusCode.Accepted));
        await ConferirMesmaRespostaAsync(primeiro, segundo);
    }

    [Test]
    public async Task Cadastrar_DuasVezesAoMesmoTempoComOMesmoEmail_UmaCriaEAsDuasDaoAMesmaResposta()
    {
        for (var rodada = 1; rodada <= 5; rodada++)
        {
            var email = NovoEmail();
            using var cliente = NovoCliente(guardarCookies: false);
            using var outroCliente = NovoCliente(guardarCookies: false);

            var respostas = await Task.WhenAll(CadastrarAsync(cliente, email), CadastrarAsync(outroCliente, email));

            await using var conexao = new NpgsqlConnection(ContasApi.Database.ConnectionString);
            var contas = await conexao.ExecuteScalarAsync<int>("SELECT count(*) FROM contas.contas WHERE email = @Email", new { Email = email });
            Assert.That(contas, Is.EqualTo(1));
            Assert.That(respostas[0].StatusCode, Is.EqualTo(HttpStatusCode.Accepted));
            await ConferirMesmaRespostaAsync(respostas[0], respostas[1]);
        }
    }
}
