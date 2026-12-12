using System.Net;
using Service.Kanban.Study.Modules.Contas.IntegrationTests.SeedWork;

namespace Service.Kanban.Study.Modules.Contas.IntegrationTests.Seguranca;

[TestFixture]
public sealed class OpenApiTests : TestBase
{
    [TestCase("/openapi/v1.json")]
    [TestCase("/swagger/index.html")]
    public async Task Documentacao_ForaDeDevelopment_NaoExiste(string rota)
    {
        using var cliente = NovoCliente();

        var resposta = await cliente.GetAsync(rota);

        Assert.That(resposta.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
    }
}
