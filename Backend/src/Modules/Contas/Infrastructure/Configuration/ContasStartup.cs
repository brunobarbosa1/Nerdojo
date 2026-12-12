using Service.Kanban.Study.BuildingBlocks.Infrastructure.Database;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Modules;
using Service.Kanban.Study.Modules.Contas.Domain.Contas.Rules;
using Service.Kanban.Study.Modules.Contas.Infrastructure.Credenciais;
using Service.Kanban.Study.Modules.Contas.Infrastructure.Credenciais.Tokens;
using Service.Kanban.Study.Modules.Contas.Infrastructure.Emails;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace Service.Kanban.Study.Modules.Contas.Infrastructure.Configuration;

public static class ContasStartup
{
    public const string Name = "Contas";

    public const string Schema = "contas";

    public const bool IsTenantScoped = false;

    private const int IteracoesDoHashDaSenha = 220_000;

    private const string NomeDaAplicacaoNasChaves = "service-kanban-study.contas";

    private static readonly ModuleConnectionPools ConnectionPools = new(MaxWriteConnections: 10, MaxReadConnections: 10);

    public static IReadOnlyList<MigrationScript> MigrationScripts { get; } =
        MigrationScriptsLoader.Load(typeof(ContasStartup).Assembly, Name);

    public static void Initialize(ModuleStartupContext context, ContasOptions options)
    {
        var module = new ModuleDescriptor(
            Name,
            Schema,
            Service.Kanban.Study.Modules.Contas.Domain.AssemblyReference.Assembly,
            Service.Kanban.Study.Modules.Contas.Application.AssemblyReference.Assembly,
            typeof(ContasStartup).Assembly,
            IsTenantScoped);

        var services = new ServiceCollection();
        services.AddModuleInfrastructure<ContasContext>(module, context, ConnectionPools);
        services.AddSingleton<ILookupNormalizer, NormalizadorDeEmail>();
        services.AddIdentityCore<Credencial>(ConfigurarIdentity)
            .AddUserStore<CredencialStore>()
            .AddTokenProvider<ProvedorDeTokenDeConfirmacao>(ProvedorDeTokenDeConfirmacao.Nome)
            .AddTokenProvider<ProvedorDeTokenDeRedefinicao>(ProvedorDeTokenDeRedefinicao.Nome);
        services.Configure<PasswordHasherOptions>(hash => hash.IterationCount = IteracoesDoHashDaSenha);
        ProtegerAsChavesDosLinks(services, options);
        services.AddSingleton(options);
        services.AddSingleton<LimiteDeEnvios>();
        services.AddSingleton<CanalDeEmails>();
        services.AddSingleton<ProcessadorDeEmails>();

        var serviceProvider = services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateOnBuild = true,
            ValidateScopes = true,
        });

        ContasCompositionRoot.Set(serviceProvider);
    }

    public static Task StartSendingEmailsAsync(CancellationToken cancellationToken) =>
        ContasCompositionRoot.ServiceProvider.GetRequiredService<ProcessadorDeEmails>().StartAsync(cancellationToken);

    public static async Task StopAsync(CancellationToken cancellationToken)
    {
        var serviceProvider = ContasCompositionRoot.Reset();
        if (serviceProvider is not null)
        {
            await serviceProvider.GetRequiredService<ProcessadorDeEmails>().StopAsync(cancellationToken);
            await serviceProvider.DisposeAsync();
        }
    }

    private static void ProtegerAsChavesDosLinks(IServiceCollection services, ContasOptions options)
    {
        var chaves = services.AddDataProtection().SetApplicationName(NomeDaAplicacaoNasChaves).PersistKeysToDbContext<ContasContext>();
        if (CertificadoDasChaves.TentarLer(options.CertificadoDasChaves, out var certificado))
        {
            chaves.ProtectKeysWithCertificate(certificado);
            services.PostConfigure<KeyManagementOptions>(gestao => gestao.XmlRepository = new ChavesCifradas(gestao.XmlRepository!));
        }
    }

    private static void ConfigurarIdentity(IdentityOptions options)
    {
        options.Password.RequiredLength = SenhaDeveTerEntre8E128CaracteresRule.TamanhoMinimo;
        options.Password.RequiredUniqueChars = 1;
        options.Password.RequireDigit = false;
        options.Password.RequireLowercase = false;
        options.Password.RequireUppercase = false;
        options.Password.RequireNonAlphanumeric = false;
        options.User.RequireUniqueEmail = true;
        options.Tokens.EmailConfirmationTokenProvider = ProvedorDeTokenDeConfirmacao.Nome;
        options.Tokens.PasswordResetTokenProvider = ProvedorDeTokenDeRedefinicao.Nome;
    }
}
