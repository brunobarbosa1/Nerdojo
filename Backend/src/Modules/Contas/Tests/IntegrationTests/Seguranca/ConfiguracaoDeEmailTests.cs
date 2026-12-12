using Service.Kanban.Study.Modules.Contas.IntegrationTests.SeedWork;

namespace Service.Kanban.Study.Modules.Contas.IntegrationTests.Seguranca;

[TestFixture]
public sealed class ConfiguracaoDeEmailTests
{
    [TestCase("App:UrlPublica", "http://nerdojo.exemplo", "App:UrlPublica")]
    [TestCase("App:UrlPublica", "", "App:UrlPublica")]
    [TestCase("App:UrlPublica", "nerdojo.exemplo", "App:UrlPublica")]
    [TestCase("Email:Servidor", "smtp.exemplo", "Email:Seguranca")]
    [TestCase("Email:Servidor", "", "Email needs Servidor")]
    [TestCase("Email:Remetente", "", "Email:Remetente")]
    [TestCase("Email:Usuario", "usuario-sem-senha", "Usuario and Senha")]
    [TestCase("Email:MaximoPorHora", "0", "Email:MaximoPorHora")]
    public void Api_ForaDeDevelopmentComConfiguracaoInsegura_NaoSobe(string nome, string valor, string mensagem)
    {
        using var factory = new ApiFactory(
            "Host=127.0.0.1;Port=1;Database=inexistente",
            ApiFactory.ChaveDeAssinatura,
            configuracao: new Dictionary<string, string> { [nome] = valor });

        var erro = Assert.Catch(() => factory.CreateClient());

        Assert.That(erro!.ToString(), Does.Contain(mensagem));
    }
}
