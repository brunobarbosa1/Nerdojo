using Service.Kanban.Study.BuildingBlocks.Infrastructure.Database;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Modules;
using Service.Kanban.Study.Modules.Contas.Domain.Contas.Rules;
using Service.Kanban.Study.Modules.Contas.Infrastructure.Credenciais;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace Service.Kanban.Study.Modules.Contas.Infrastructure.Configuration;

public static class ContasStartup
{
    public const string Name = "Contas";

    public const string Schema = "contas";

    public const bool IsTenantScoped = false;

    private static readonly ModuleConnectionPools ConnectionPools = new(MaxWriteConnections: 10, MaxReadConnections: 10);

    public static IReadOnlyList<MigrationScript> MigrationScripts { get; } =
        MigrationScriptsLoader.Load(typeof(ContasStartup).Assembly, Name);

    public static void Initialize(ModuleStartupContext context)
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
        services.AddIdentityCore<Credencial>(ConfigurarIdentity).AddUserStore<CredencialStore>();

        var serviceProvider = services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateOnBuild = true,
            ValidateScopes = true,
        });

        ContasCompositionRoot.Set(serviceProvider);
    }

    public static async Task StopAsync()
    {
        var serviceProvider = ContasCompositionRoot.Reset();
        if (serviceProvider is not null)
        {
            await serviceProvider.DisposeAsync();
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
    }
}
