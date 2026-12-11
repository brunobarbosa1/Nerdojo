using Microsoft.Extensions.DependencyInjection;

namespace Service.Kanban.Study.Modules.Quadro.Infrastructure.Configuration;

internal static class QuadroCompositionRoot
{
    private static ServiceProvider? _serviceProvider;

    internal static IServiceProvider ServiceProvider =>
        _serviceProvider ?? throw new InvalidOperationException("Quadro module is not initialized. Call QuadroStartup.Initialize first.");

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
