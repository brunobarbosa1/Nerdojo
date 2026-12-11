using Service.Kanban.Study.BuildingBlocks.Infrastructure.Database;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Inbox;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Modules;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Service.Kanban.Study.Modules.Quadro.Infrastructure.Configuration;

public static class QuadroStartup
{
    public const string Name = "Quadro";

    public const string Schema = "quadro";

    public const bool IsTenantScoped = true;

    private static readonly Type[] SubscribedIntegrationEvents =
    [
    ];

    private static ModuleBackgroundProcessing? _backgroundProcessing;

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
        services.AddModuleInfrastructure<QuadroContext>(module, context, SubscribedIntegrationEvents);

        var serviceProvider = services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateOnBuild = true,
            ValidateScopes = true,
        });

        QuadroCompositionRoot.Set(serviceProvider);

        IntegrationEventsSubscriber.SubscribeAll(serviceProvider, context.EventsBus, SubscribedIntegrationEvents);

        _backgroundProcessing = ModuleBackgroundProcessing.Start(
            serviceProvider,
            context.ProcessingOptions,
            context.LoggerFactory.CreateLogger($"{Name}.BackgroundProcessing"));
    }

    public static Task RunProcessingCycleAsync(CancellationToken cancellationToken = default) =>
        ModuleBackgroundProcessing.RunCycleAsync(QuadroCompositionRoot.ServiceProvider, cancellationToken);

    public static async Task StopAsync()
    {
        if (_backgroundProcessing is not null)
        {
            await _backgroundProcessing.DisposeAsync();
            _backgroundProcessing = null;
        }

        var serviceProvider = QuadroCompositionRoot.Reset();
        if (serviceProvider is not null)
        {
            await serviceProvider.DisposeAsync();
        }
    }
}
