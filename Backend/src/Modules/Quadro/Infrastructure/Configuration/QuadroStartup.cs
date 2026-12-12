using Service.Kanban.Study.BuildingBlocks.Infrastructure.Database;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Modules;
using Microsoft.Extensions.DependencyInjection;

namespace Service.Kanban.Study.Modules.Quadro.Infrastructure.Configuration;

public static class QuadroStartup
{
    public const string Name = "Quadro";

    public const string Schema = "quadro";

    public const bool IsTenantScoped = true;

    private static readonly ModuleConnectionPools ConnectionPools = new(MaxWriteConnections: 20, MaxReadConnections: 30);

    public static IReadOnlyList<MigrationScript> MigrationScripts { get; } =
        MigrationScriptsLoader.Load(typeof(QuadroStartup).Assembly, Name);

    public static void Initialize(ModuleStartupContext context)
    {
        var module = new ModuleDescriptor(
            Name,
            Schema,
            Service.Kanban.Study.Modules.Quadro.Domain.AssemblyReference.Assembly,
            Service.Kanban.Study.Modules.Quadro.Application.AssemblyReference.Assembly,
            typeof(QuadroStartup).Assembly,
            IsTenantScoped);

        var services = new ServiceCollection();
        services.AddModuleInfrastructure<QuadroContext>(module, context, ConnectionPools);

        var serviceProvider = services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateOnBuild = true,
            ValidateScopes = true,
        });

        QuadroCompositionRoot.Set(serviceProvider);
    }

    public static async Task StopAsync()
    {
        var serviceProvider = QuadroCompositionRoot.Reset();
        if (serviceProvider is not null)
        {
            await serviceProvider.DisposeAsync();
        }
    }
}
