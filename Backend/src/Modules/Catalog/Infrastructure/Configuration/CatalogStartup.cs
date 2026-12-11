using Service.Kanban.Study.BuildingBlocks.Infrastructure.Database;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Inbox;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Modules;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Service.Kanban.Study.Modules.Catalog.Infrastructure.Configuration;

/// Module initialization (ADR 0006, 0016). The host calls Initialize once at startup and StopAsync on shutdown.
public static class CatalogStartup
{
    public const string Name = "Catalog";

    public const string Schema = "catalog";

    /// ADR 0033: true when every aggregate of the module belongs to a tenant (customer account).
    public const bool IsTenantScoped = true;

    /// Integration events from OTHER modules this module reacts to. For each one, add an
    /// IIntegrationEventHandler in Application (skill /new-integration-event). Example:
    /// typeof(Service.Kanban.Study.Modules.Sales.IntegrationEvents.OrderPlacedIntegrationEvent).
    private static readonly Type[] SubscribedIntegrationEvents =
    [
    ];

    private static ModuleBackgroundProcessing? _backgroundProcessing;

    public static IReadOnlyList<MigrationScript> MigrationScripts { get; } =
        MigrationScriptsLoader.Load(typeof(CatalogStartup).Assembly, Name);

    public static void Initialize(ModuleStartupContext context)
    {
        var module = new ModuleDescriptor(
            Name,
            Schema,
            Service.Kanban.Study.Modules.Catalog.Domain.AssemblyReference.Assembly,
            Service.Kanban.Study.Modules.Catalog.Application.AssemblyReference.Assembly,
            typeof(CatalogStartup).Assembly,
            IsTenantScoped);

        var services = new ServiceCollection();
        services.AddModuleInfrastructure<CatalogContext>(module, context, SubscribedIntegrationEvents);

        // Module-specific registrations that do not follow a convention go here (rare).
        var serviceProvider = services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateOnBuild = true,
            ValidateScopes = true,
        });

        CatalogCompositionRoot.Set(serviceProvider);

        IntegrationEventsSubscriber.SubscribeAll(serviceProvider, context.EventsBus, SubscribedIntegrationEvents);

        _backgroundProcessing = ModuleBackgroundProcessing.Start(
            serviceProvider,
            context.ProcessingOptions,
            context.LoggerFactory.CreateLogger($"{Name}.BackgroundProcessing"));
    }

    /// Runs outbox → inbox → internal commands once. Used by integration tests (processing disabled there).
    public static Task RunProcessingCycleAsync(CancellationToken cancellationToken = default) =>
        ModuleBackgroundProcessing.RunCycleAsync(CatalogCompositionRoot.ServiceProvider, cancellationToken);

    public static async Task StopAsync()
    {
        if (_backgroundProcessing is not null)
        {
            await _backgroundProcessing.DisposeAsync();
            _backgroundProcessing = null;
        }

        var serviceProvider = CatalogCompositionRoot.Reset();
        if (serviceProvider is not null)
        {
            await serviceProvider.DisposeAsync();
        }
    }
}
