using Microsoft.Extensions.DependencyInjection;

namespace Service.Kanban.Study.Modules.Catalog.Infrastructure.Configuration;

/// The module's own DI container (ADR 0016). Set by CatalogStartup.Initialize.
internal static class CatalogCompositionRoot
{
    private static ServiceProvider? _serviceProvider;

    internal static IServiceProvider ServiceProvider =>
        _serviceProvider ?? throw new InvalidOperationException("Catalog module is not initialized. Call CatalogStartup.Initialize first.");

    internal static void Set(ServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    internal static ServiceProvider? Reset()
    {
        var serviceProvider = _serviceProvider;
        _serviceProvider = null;
        return serviceProvider;
    }
}
