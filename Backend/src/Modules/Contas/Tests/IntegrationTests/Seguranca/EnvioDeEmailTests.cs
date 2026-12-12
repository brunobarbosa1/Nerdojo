using System.Diagnostics;
using System.Net;
using Service.Kanban.Study.Modules.Contas.IntegrationTests.SeedWork;

namespace Service.Kanban.Study.Modules.Contas.IntegrationTests.Seguranca;

[TestFixture]
public sealed class EnvioDeEmailTests : TestBase
{
    private const int EnviosRecusados = 8;

    [TestCase(451)]
    [TestCase(550)]
    public async Task Enviar_ComVariosEnviosRecusadosAntes_NaoAtrasaOEmailDeOutraPessoa(int codigoDaRecusa)
    {
        var recusados = Enumerable.Range(1, EnviosRecusados).Select(_ => NovoEmail()).ToList();
        await using (await ContasApi.CaixaDeEntrada.RecusarDestinatariosAsync(codigoDaRecusa))
        {
            foreach (var email in recusados)
            {
                await PostarDeOutroIpAsync("cadastro", new { nome = "Pessoa de Teste", email, senha = SenhaPadrao });
            }

            await Task.Delay(TimeSpan.FromSeconds(1));
            Assert.That(await ContasApi.CaixaDeEntrada.RecebidosAsync(recusados[0]), Is.Empty);
        }

        var cronometro = Stopwatch.StartNew();
        await ContasApi.CaixaDeEntrada.EsperarAsync(await NovaContaAsync(), EmailRecebido.Confirmacao);

        Assert.That(cronometro.Elapsed, Is.LessThan(TimeSpan.FromSeconds(3)));
        if (codigoDaRecusa == 451)
        {
            await ContasApi.CaixaDeEntrada.EsperarAsync(recusados[0], EmailRecebido.Confirmacao);
        }
        else
        {
            await Task.Delay(TimeSpan.FromSeconds(6));
            Assert.That(await ContasApi.CaixaDeEntrada.RecebidosAsync(recusados[0]), Is.Empty);
        }
    }

    [Test]
    public async Task PedirLink_ComOServidorDeEmailTravado_RespondeIgualESemEsperar()
    {
        var email = await NovaContaConfirmadaAsync();
        var cronometro = Stopwatch.StartNew();
        HttpResponseMessage comConta;
        HttpResponseMessage semConta;
        await using (await ContasApi.CaixaDeEntrada.TravarAsync())
        {
            cronometro.Restart();
            comConta = await PostarDeOutroIpAsync("esqueci-a-senha", new { email });
            semConta = await PostarDeOutroIpAsync("esqueci-a-senha", new { email = NovoEmail() });
            cronometro.Stop();
        }

        Assert.That(cronometro.Elapsed, Is.LessThan(TimeSpan.FromSeconds(2)));
        Assert.That(comConta.StatusCode, Is.EqualTo(HttpStatusCode.Accepted));
        await ConferirMesmaRespostaAsync(comConta, semConta);
        await ContasApi.CaixaDeEntrada.EsperarAsync(email, EmailRecebido.Redefinicao);
    }

    [Test]
    public async Task Logs_DosFluxosDeConta_NaoTemEmailSenhaNemToken()
    {
        var senha = $"senha-{Guid.NewGuid():N}";
        var novaSenha = $"senha-{Guid.NewGuid():N}";
        var recusado = NovoEmail();
        await using (await ContasApi.CaixaDeEntrada.RecusarDestinatariosAsync(codigo: 550))
        {
            await PostarDeOutroIpAsync("cadastro", new { nome = "Pessoa de Teste", email = recusado, senha });
            await Task.Delay(TimeSpan.FromSeconds(1));
        }

        var email = await NovaContaAsync(senha);
        var confirmacao = (await ContasApi.CaixaDeEntrada.EsperarAsync(email, EmailRecebido.Confirmacao)).Link;
        await PostarDeOutroIpAsync("confirmar-email", new { conta = confirmacao.Conta, token = confirmacao.Token, senha });
        await PostarDeOutroIpAsync("esqueci-a-senha", new { email });
        var redefinicao = (await ContasApi.CaixaDeEntrada.EsperarAsync(email, EmailRecebido.Redefinicao)).Link;
        await PostarDeOutroIpAsync("redefinir-senha", new { conta = redefinicao.Conta, token = redefinicao.Token, novaSenha });
        await EntrarERetornarTokenAsync(email, novaSenha);

        var logs = ContasApi.Logs.Ler();
        Assert.Multiple(() =>
        {
            Assert.That(logs, Does.Contain("EnviarRedefinicaoDeSenhaCommand").And.Contain("EnvioDeEmailFalhouException"));
            foreach (var segredo in new[] { email, recusado, senha, novaSenha, confirmacao.Token, redefinicao.Token })
            {
                Assert.That(logs.Contains(segredo, StringComparison.OrdinalIgnoreCase), Is.False);
            }
        });
    }

    [TestCase("joao..silva@teste.com.br")]
    [TestCase("joao.@teste.com.br")]
    [TestCase("joao@teste..com.br")]
    [TestCase("joao@.com.br")]
    [TestCase("joao@ｇmail.com")]
    [TestCase("joao@gm­ail.com")]
    [TestCase("joao@gmail。com")]
    [TestCase("joao@gmail​.com")]
    [TestCase("a@teste.com,b@teste.com")]
    [TestCase("Joao <joao@teste.com.br>")]
    public async Task PedirLinkOuCadastrar_ComEnderecoForaDoFormatoOuDisfarcado_Retorna400(string email)
    {
        var cadastro = await PostarDeOutroIpAsync("cadastro", new { nome = "Pessoa de Teste", email, senha = SenhaPadrao });
        var pedido = await PostarDeOutroIpAsync("esqueci-a-senha", new { email });

        Assert.Multiple(() =>
        {
            Assert.That(cadastro.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(pedido.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        });
    }
}
