using System.Text;
using System.Xml.Linq;
using Dapper;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.AspNetCore.DataProtection.Repositories;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Service.Kanban.Study.Modules.Contas.Infrastructure.Credenciais.Tokens;

namespace Service.Kanban.Study.Modules.Contas.IntegrationTests.SeedWork;

public static class FabricaDeTokens
{
    private const string NomeDaAplicacao = "service-kanban-study.contas";

    public static Task<string> ConfirmacaoAsync(Guid conta, TimeSpan idade) =>
        CriarAsync(conta, idade, "confirmacao-de-email", "EmailConfirmation");

    public static Task<string> RedefinicaoAsync(Guid conta, TimeSpan idade) =>
        CriarAsync(conta, idade, "redefinicao-de-senha", "ResetPassword");

    public static Task<string> RedefinicaoComAChaveAsync(Guid conta, string chave) =>
        CriarAsync(conta, TimeSpan.Zero, "redefinicao-de-senha", "ResetPassword", [chave]);

    public static string NovaChaveEmClaro()
    {
        var repositorio = new ChavesDoBanco([]);
        var services = new ServiceCollection();
        services.AddDataProtection().SetApplicationName(NomeDaAplicacao);
        services.Configure<KeyManagementOptions>(options => options.XmlRepository = repositorio);
        using var serviceProvider = services.BuildServiceProvider();
        serviceProvider.GetRequiredService<IDataProtectionProvider>().CreateProtector("qualquer").Protect([]);

        return repositorio.GetAllElements().Single().ToString(SaveOptions.DisableFormatting);
    }

    private static async Task<string> CriarAsync(
        Guid conta,
        TimeSpan idade,
        string provedor,
        string finalidade,
        IReadOnlyCollection<string>? chavesUsadas = null)
    {
        await using var conexao = new NpgsqlConnection(ContasApi.Database.ConnectionString);
        var chaves = chavesUsadas ?? (await conexao.QueryAsync<string>("SELECT xml FROM contas.chaves_de_protecao")).ToList();
        var stamp = await conexao.ExecuteScalarAsync<string>(
            "SELECT security_stamp FROM contas.credenciais WHERE id = @Conta",
            new { Conta = conta });

        var services = new ServiceCollection();
        if (!CertificadoDasChaves.TentarLer(ApiFactory.CertificadoDasChavesEmBase64, out var certificado))
        {
            throw new InvalidOperationException("O certificado de teste não foi lido.");
        }

        services.AddDataProtection()
            .SetApplicationName(NomeDaAplicacao)
            .ProtectKeysWithCertificate(certificado)
            .DisableAutomaticKeyGeneration();
        services.Configure<KeyManagementOptions>(options => options.XmlRepository = new ChavesDoBanco(chaves));
        await using var serviceProvider = services.BuildServiceProvider();
        var protector = serviceProvider.GetRequiredService<IDataProtectionProvider>().CreateProtector(provedor);

        using var conteudo = new MemoryStream();
        await using (var escrita = new BinaryWriter(conteudo, Encoding.UTF8, leaveOpen: true))
        {
            escrita.Write(DateTimeOffset.UtcNow.Subtract(idade).UtcTicks);
            escrita.Write(conta.ToString());
            escrita.Write(finalidade);
            escrita.Write(stamp!);
        }

        var tokenDoIdentity = Convert.ToBase64String(protector.Protect(conteudo.ToArray()));

        return WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(tokenDoIdentity));
    }

    private sealed class ChavesDoBanco(IEnumerable<string> chaves) : IXmlRepository
    {
        private readonly List<string> _chaves = [.. chaves];

        public IReadOnlyCollection<XElement> GetAllElements() => _chaves.Select(XElement.Parse).ToList();

        public void StoreElement(XElement element, string friendlyName) => _chaves.Add(element.ToString());
    }
}
