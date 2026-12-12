using System.Net;
using Dapper;
using Npgsql;
using Service.Kanban.Study.Modules.Contas.IntegrationTests.SeedWork;

namespace Service.Kanban.Study.Modules.Contas.IntegrationTests.Seguranca;

[TestFixture]
public sealed class ChavesDosLinksTests : TestBase
{
    [Test]
    public async Task ChavesQueAssinamOsLinks_NaoFicamLegiveisNoBanco()
    {
        var email = await NovaContaAsync();
        await ContasApi.CaixaDeEntrada.EsperarAsync(email, EmailRecebido.Confirmacao);

        await using var conexao = new NpgsqlConnection(ContasApi.Database.ConnectionString);
        var chaves = (await conexao.QueryAsync<string>("SELECT xml FROM contas.chaves_de_protecao")).ToList();

        Assert.That(chaves, Is.Not.Empty);
        Assert.That(chaves, Has.All.Contains("EncryptedData").And.All.Not.Contains("<masterKey"));
    }

    [Test]
    public async Task RedefinirSenha_ComLinkFeitoComChaveEmClaroQueEstaNoBanco_Retorna400()
    {
        var email = await NovaContaConfirmadaAsync();
        var chave = FabricaDeTokens.NovaChaveEmClaro();
        await using var conexao = new NpgsqlConnection(ContasApi.Database.ConnectionString);
        await conexao.ExecuteAsync("INSERT INTO contas.chaves_de_protecao (xml) VALUES (@chave)", new { chave });
        try
        {
            await ContasApi.ReiniciarAsync();
            var conta = await conexao.QuerySingleAsync<Guid>("SELECT id FROM contas.credenciais WHERE normalized_email = @email", new { email });
            var forjado = await FabricaDeTokens.RedefinicaoComAChaveAsync(conta, chave);

            var comLinkForjado = await PostarDeOutroIpAsync("redefinir-senha", new { conta, token = forjado, novaSenha = "senha-do-invasor-1" });

            Assert.That(comLinkForjado.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            await PostarDeOutroIpAsync("esqueci-a-senha", new { email });
            var link = (await ContasApi.CaixaDeEntrada.EsperarAsync(email, EmailRecebido.Redefinicao)).Link;
            var comLinkRecebido = await PostarDeOutroIpAsync("redefinir-senha", new { conta, token = link.Token, novaSenha = "senha-do-dono-1" });
            Assert.That(comLinkRecebido.StatusCode, Is.EqualTo(HttpStatusCode.NoContent));
        }
        finally
        {
            await conexao.ExecuteAsync("DELETE FROM contas.chaves_de_protecao WHERE xml = @chave", new { chave });
        }
    }

    [Test]
    public void Api_ComCertificadoDeChaveCurta_NaoSobeENaoMostraOCertificado() =>
        ConferirQueNaoSobe(ApiFactory.NovoCertificadoDasChaves(tamanho: 1024));

    [TestCase("")]
    [TestCase("nao-e-base64")]
    [TestCase("bmFvIGUgdW0gY2VydGlmaWNhZG8=")]
    public void Api_ForaDeDevelopmentSemCertificadoValido_NaoSobe(string certificado) => ConferirQueNaoSobe(certificado);

    private static void ConferirQueNaoSobe(string certificado)
    {
        using var factory = new ApiFactory(
            "Host=127.0.0.1;Port=1;Database=inexistente",
            ApiFactory.ChaveDeAssinatura,
            configuracao: new Dictionary<string, string> { ["App:CertificadoDasChaves"] = certificado });

        var erro = Assert.Catch(() => factory.CreateClient());

        Assert.That(erro!.ToString(), Does.Contain("App:CertificadoDasChaves"));
        Assert.That(certificado.Length > 0 && erro.ToString().Contains(certificado, StringComparison.Ordinal), Is.False);
    }
}
