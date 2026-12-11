using Service.Kanban.Study.Modules.Contas.IntegrationTests.SeedWork;

namespace Service.Kanban.Study.Modules.Contas.IntegrationTests.Seguranca;

[TestFixture]
public sealed class ChaveDeAssinaturaTests
{
    [TestCase("uma frase legivel com bem mais de trinta e dois caracteres")]
    [TestCase("c2hvcnQta2V5LWJhc2U2NA==")]
    public void Api_ComChaveQueNaoEBase64DeAoMenos32Bytes_NaoSobe(string chave)
    {
        using var factory = new ApiFactory("Host=127.0.0.1;Port=1;Database=inexistente", chave);

        var erro = Assert.Catch(() => factory.CreateClient());

        Assert.That(MensagensDe(erro), Has.Some.Contains("Authentication:Jwt"));
    }

    private static IEnumerable<string> MensagensDe(Exception? erro)
    {
        for (var atual = erro; atual is not null; atual = atual.InnerException)
        {
            yield return atual.Message;
        }
    }
}
