using System.Net;
using Service.Kanban.Study.Modules.Contas.IntegrationTests.SeedWork;

namespace Service.Kanban.Study.Modules.Contas.IntegrationTests.Seguranca;

[TestFixture]
public sealed class CadastroSimultaneoTests : TestBase
{
    [Test]
    public async Task Cadastrar_DuasVezesAoMesmoTempoComOMesmoEmail_UmaCriaEOutraRetorna409SemCookieNemDetalheInterno()
    {
        for (var rodada = 1; rodada <= 5; rodada++)
        {
            var email = NovoEmail();
            using var cliente = NovoCliente(guardarCookies: false);
            using var outroCliente = NovoCliente(guardarCookies: false);

            var respostas = await Task.WhenAll(CadastrarAsync(cliente, email), CadastrarAsync(outroCliente, email));

            var recusada = respostas.SingleOrDefault(resposta => resposta.StatusCode == HttpStatusCode.Conflict);
            Assert.That(
                respostas.Select(resposta => resposta.StatusCode).Order(),
                Is.EqualTo(new[] { HttpStatusCode.Created, HttpStatusCode.Conflict }));
            var corpo = await recusada!.Content.ReadAsStringAsync();
            Assert.Multiple(() =>
            {
                Assert.That(CookieDeAcesso(recusada), Is.Null);
                Assert.That(corpo, Does.Not.Contain("ux_").And.Not.Contain("23505").And.Not.Contain(email));
            });
        }
    }
}
