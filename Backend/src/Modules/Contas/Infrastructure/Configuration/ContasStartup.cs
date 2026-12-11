using Service.Kanban.Study.BuildingBlocks.Infrastructure.Database;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Inbox;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Modules;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Service.Kanban.Study.Modules.Contas.Infrastructure.Configuration;

public static class ContasStartup
{
    public const string Name = "Contas";

    public const string Schema = "contas";

    public const bool IsTenantScoped = false;

    private static readonly Type[] SubscribedIntegrationEvents =
    [
    ];

    private static ModuleBackgroundProcessing? _backgroundProcessing;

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
        services.AddModuleInfrastructure<ContasContext>(module, context, SubscribedIntegrationEvents);

        var serviceProvider = services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateOnBuild = true,
            ValidateScopes = true,
        });

        ContasCompositionRoot.Set(serviceProvider);

        IntegrationEventsSubscriber.SubscribeAll(serviceProvider, context.EventsBus, SubscribedIntegrationEvents);

        _backgroundProcessing = ModuleBackgroundProcessing.Start(
            serviceProvider,
            context.ProcessingOptions,
            context.LoggerFactory.CreateLogger($"{Name}.BackgroundProcessing"));
    }

    public static Task RunProcessingCycleAsync(CancellationToken cancellationToken = default) =>
        ModuleBackgroundProcessing.RunCycleAsync(ContasCompositionRoot.ServiceProvider, cancellationToken);

    public static async Task StopAsync()
    {
        if (_backgroundProcessing is not null)
        {
            await _backgroundProcessing.DisposeAsync();
            _backgroundProcessing = null;
        }

        var serviceProvider = ContasCompositionRoot.Reset();
        if (serviceProvider is not null)
        {
            await serviceProvider.DisposeAsync();
        }
    }
}
