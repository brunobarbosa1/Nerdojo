using Microsoft.Extensions.DependencyInjection;

namespace Service.Kanban.Study.Modules.Contas.Infrastructure.Configuration;

internal static class ContasCompositionRoot
{
    private static ServiceProvider? _serviceProvider;

    internal static IServiceProvider ServiceProvider =>
        _serviceProvider ?? throw new InvalidOperationException("Contas module is not initialized. Call ContasStartup.Initialize first.");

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
