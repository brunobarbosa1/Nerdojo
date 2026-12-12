using System.Net;
using Service.Kanban.Study.Modules.Contas.IntegrationTests.SeedWork;

namespace Service.Kanban.Study.Modules.Contas.IntegrationTests.Seguranca;

[TestFixture]
public sealed class LimiteDeEnviosTests : TestBase
{
    [TearDown]
    public Task VoltarAoLimiteNormalAsync() => ContasApi.ReiniciarAsync();

    [Test]
    public async Task Enviar_AcimaDoLimiteDaHora_SoAtendeQuemRecuperaContaConfirmadaERespondeIgual()
    {
        await ContasApi.ReiniciarAsync(maximoDeEmailsPorHora: 8);
        var confirmada = await NovaContaAsync();
        var link = (await ContasApi.CaixaDeEntrada.EsperarAsync(confirmada, EmailRecebido.Confirmacao)).Link;
        var confirmacao = await PostarDeOutroIpAsync("confirmar-email", new { conta = link.Conta, token = link.Token, senha = SenhaPadrao });
        Assert.That(confirmacao.StatusCode, Is.EqualTo(HttpStatusCode.NoContent));

        var novas = new List<string>();
        for (var numero = 1; numero <= 10; numero++)
        {
            novas.Add(await NovaContaAsync());
        }

        await Task.Delay(TimeSpan.FromSeconds(2));
        var semConfirmar = await PostarDeOutroIpAsync("esqueci-a-senha", new { email = novas[0] });
        var respostas = new List<HttpResponseMessage>();
        for (var numero = 1; numero <= 3; numero++)
        {
            respostas.Add(await PostarDeOutroIpAsync("esqueci-a-senha", new { email = confirmada }));
        }

        await Task.Delay(TimeSpan.FromSeconds(2));
        var confirmacoes = 0;
        foreach (var nova in novas)
        {
            confirmacoes += (await ContasApi.CaixaDeEntrada.RecebidosAsync(nova)).Count(email => email.Assunto == EmailRecebido.Confirmacao);
        }

        var daNaoConfirmada = await ContasApi.CaixaDeEntrada.RecebidosAsync(novas[0]);
        var daConfirmada = await ContasApi.CaixaDeEntrada.RecebidosAsync(confirmada);
        Assert.Multiple(() =>
        {
            Assert.That(confirmacoes, Is.EqualTo(5));
            Assert.That(daNaoConfirmada.Count(email => email.Assunto == EmailRecebido.Redefinicao), Is.Zero);
            Assert.That(daConfirmada.Count(email => email.Assunto == EmailRecebido.Redefinicao), Is.EqualTo(2));
            Assert.That(respostas.Select(resposta => resposta.StatusCode), Has.All.EqualTo(HttpStatusCode.Accepted));
        });
        await ConferirMesmaRespostaAsync(respostas[0], respostas[2]);
        await ConferirMesmaRespostaAsync(respostas[0], semConfirmar);
    }

    [Test]
    public async Task Enviar_ComFalhaPassageiraDoServidor_NaoGastaOLimiteDaHora()
    {
        await ContasApi.ReiniciarAsync(maximoDeEmailsPorHora: 4);
        await using (await ContasApi.CaixaDeEntrada.RecusarDestinatariosAsync(codigo: 451))
        {
            for (var numero = 1; numero <= 3; numero++)
            {
                await NovaContaAsync();
            }

            await Task.Delay(TimeSpan.FromSeconds(1));
        }

        await ContasApi.CaixaDeEntrada.EsperarAsync(await NovaContaAsync(), EmailRecebido.Confirmacao);
    }

    [Test]
    public async Task Enviar_ComRecusaDefinitiva_GastaOLimiteDaHora()
    {
        await ContasApi.ReiniciarAsync(maximoDeEmailsPorHora: 4);
        await using (await ContasApi.CaixaDeEntrada.RecusarDestinatariosAsync(codigo: 550))
        {
            for (var numero = 1; numero <= 3; numero++)
            {
                await NovaContaAsync();
            }

            await Task.Delay(TimeSpan.FromSeconds(1));
        }

        var acimaDoLimite = await NovaContaAsync();
        await Task.Delay(TimeSpan.FromSeconds(2));

        Assert.That(await ContasApi.CaixaDeEntrada.RecebidosAsync(acimaDoLimite), Is.Empty);
    }

    [Test]
    public async Task Enviar_QuandoOServidorAceitaEARespostaSePerde_GastaOLimiteDaHora()
    {
        using var servidor = new SmtpQuePerdeAResposta();
        await ContasApi.ReiniciarAsync(maximoDeEmailsPorHora: 4, servidor.Porta);

        for (var numero = 1; numero <= 6; numero++)
        {
            await NovaContaAsync();
        }

        await Task.Delay(TimeSpan.FromSeconds(2));

        Assert.That(servidor.MensagensAceitas, Is.EqualTo(3));
    }
}
