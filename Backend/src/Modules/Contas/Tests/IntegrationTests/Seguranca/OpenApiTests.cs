using System.Net;
using Service.Kanban.Study.Modules.Contas.IntegrationTests.SeedWork;

namespace Service.Kanban.Study.Modules.Contas.IntegrationTests.Seguranca;

[TestFixture]
public sealed class OpenApiTests : TestBase
{
    [Test]
    public async Task OpenApi_ForaDeDevelopment_NaoExiste()
    {
        using var cliente = NovoCliente();

        var resposta = await cliente.GetAsync("/openapi/v1.json");

        Assert.That(resposta.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
    }
}
