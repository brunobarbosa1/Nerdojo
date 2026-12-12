using System.Net;
using Service.Kanban.Study.Modules.Contas.IntegrationTests.SeedWork;

namespace Service.Kanban.Study.Modules.Contas.IntegrationTests.Seguranca;

[TestFixture]
public sealed class EmailNaoReveladoTests : TestBase
{
    [TestCase(true)]
    [TestCase(false)]
    public async Task Cadastrar_ComEmailQueJaTemConta_DaAMesmaRespostaEAvisaODono(bool confirmada)
    {
        var emailComConta = confirmada ? await NovaContaConfirmadaAsync() : await NovaContaAsync();
        var emailNovo = NovoEmail();
        using var cliente = NovoCliente(guardarCookies: false);

        var comEmailNovo = await CadastrarAsync(cliente, emailNovo, "senha-do-cadastro-1");
        var comEmailExistente = await CadastrarAsync(cliente, $" {emailComConta.ToUpperInvariant()}", "senha-do-cadastro-1");

        Assert.That(comEmailNovo.StatusCode, Is.EqualTo(HttpStatusCode.Accepted));
        Assert.That(CookieDeAcesso(comEmailNovo), Is.Null);
        await ConferirMesmaRespostaAsync(comEmailNovo, comEmailExistente);
        await ContasApi.CaixaDeEntrada.EsperarAsync(emailNovo, EmailRecebido.Confirmacao);
        await ContasApi.CaixaDeEntrada.EsperarAsync(emailComConta, EmailRecebido.TentativaDeCadastro);
        var doNovo = await ContasApi.CaixaDeEntrada.RecebidosAsync(emailNovo);
        Assert.That(doNovo, Has.Count.EqualTo(1));
    }

    [TestCase("esqueci-a-senha")]
    [TestCase("reenviar-confirmacao")]
    public async Task PedirLink_ComOuSemConta_DaAMesmaResposta(string acao)
    {
        var semConfirmar = await NovaContaAsync();
        var confirmada = await NovaContaConfirmadaAsync();
        var inexistente = NovoEmail();
        using var cliente = NovoCliente(guardarCookies: false);

        var respostaInexistente = await PostarAsync(cliente, acao, new { email = inexistente });
        var respostaSemConfirmar = await PostarAsync(cliente, acao, new { email = semConfirmar });
        var respostaConfirmada = await PostarAsync(cliente, acao, new { email = confirmada });

        Assert.That(respostaInexistente.StatusCode, Is.EqualTo(HttpStatusCode.Accepted));
        await ConferirMesmaRespostaAsync(respostaInexistente, respostaSemConfirmar);
        await ConferirMesmaRespostaAsync(respostaInexistente, respostaConfirmada);
        await ContasApi.CaixaDeEntrada.EsperarAsync(semConfirmar, acao == "esqueci-a-senha" ? EmailRecebido.Redefinicao : EmailRecebido.Confirmacao);
        Assert.That(await ContasApi.CaixaDeEntrada.RecebidosAsync(inexistente), Is.Empty);
    }
}
