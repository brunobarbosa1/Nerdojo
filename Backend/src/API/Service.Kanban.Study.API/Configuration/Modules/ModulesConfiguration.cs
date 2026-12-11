using Service.Kanban.Study.BuildingBlocks.Infrastructure.Database;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Modules;
using Service.Kanban.Study.Modules.Catalog.Application.Contracts;
using Service.Kanban.Study.Modules.Catalog.Infrastructure;
using Service.Kanban.Study.Modules.Catalog.Infrastructure.Configuration;
using Service.Kanban.Study.Modules.Contas.Application.Contracts;
using Service.Kanban.Study.Modules.Contas.Infrastructure;
using Service.Kanban.Study.Modules.Contas.Infrastructure.Configuration;
using Service.Kanban.Study.Modules.Quadro.Application.Contracts;
using Service.Kanban.Study.Modules.Quadro.Infrastructure;
using Service.Kanban.Study.Modules.Quadro.Infrastructure.Configuration;

namespace Service.Kanban.Study.API.Configuration.Modules;

/// THE single place where the host knows the modules. Adding a module = one line in each member below
/// (the /new-module skill does it). Controllers are discovered automatically; they only use the module facade.
internal static class ModulesConfiguration
{
    public static IReadOnlyList<MigrationScript> MigrationScripts { get; } =
    [
        .. CatalogStartup.MigrationScripts,
        .. ContasStartup.MigrationScripts,
        .. QuadroStartup.MigrationScripts,
    ];

    public static IServiceCollection AddModules(this IServiceCollection services)
    {
        services.AddSingleton<ICatalogModule, CatalogModule>();
        services.AddSingleton<IContasModule, ContasModule>();
        services.AddSingleton<IQuadroModule, QuadroModule>();

        services.AddHostedService<ModulesHostedService>();

        return services;
    }

    public static void InitializeModules(ModuleStartupContext context)
    {
        CatalogStartup.Initialize(context);
        ContasStartup.Initialize(context);
        QuadroStartup.Initialize(context);
    }

    public static async Task StopModulesAsync()
    {
        await CatalogStartup.StopAsync();
        await ContasStartup.StopAsync();
        await QuadroStartup.StopAsync();
    }

    public static async Task MigrateDatabaseAsync(
        IConfiguration configuration,
        ILoggerFactory loggerFactory,
        CancellationToken cancellationToken = default)
    {
        await DatabaseMigrator.MigrateAsync(
            GetConnectionString(configuration),
            MigrationScripts,
            loggerFactory.CreateLogger(nameof(DatabaseMigrator)),
            cancellationToken);
    }

    public static string GetConnectionString(IConfiguration configuration) =>
        configuration.GetConnectionString("Database") is { Length: > 0 } connectionString
            ? connectionString
            : throw new InvalidOperationException("Connection string 'Database' is not configured.");
}
