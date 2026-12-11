using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.Extensions.DependencyInjection;

namespace Service.Kanban.Study.BuildingBlocks.Infrastructure.Modules;

internal static class AssemblyScanning
{
    public static void AddClosedGenericImplementations(
        this IServiceCollection services,
        Assembly assembly,
        Type openGenericInterface)
    {
        foreach (var type in GetConcreteTypes(assembly))
        {
            var serviceTypes = type.GetInterfaces()
                .Where(@interface => @interface.IsGenericType && @interface.GetGenericTypeDefinition() == openGenericInterface);

            foreach (var serviceType in serviceTypes)
            {
                services.AddScoped(serviceType, type);
            }
        }
    }

    public static void AddImplementationsOfInterfacesDeclaredIn(
        this IServiceCollection services,
        Assembly implementationsAssembly,
        params Assembly[] interfacesAssemblies)
    {
        foreach (var type in GetConcreteTypes(implementationsAssembly))
        {
            var serviceTypes = type.GetInterfaces()
                .Where(@interface => !@interface.IsGenericType
                    && interfacesAssemblies.Contains(@interface.Assembly)
                    && !IsModuleContract(@interface));

            foreach (var serviceType in serviceTypes)
            {
                services.AddScoped(serviceType, type);
            }
        }
    }

    private static bool IsModuleContract(Type @interface) =>
        @interface.Namespace is not null && @interface.Namespace.EndsWith(".Contracts", StringComparison.Ordinal);

    private static IEnumerable<Type> GetConcreteTypes(Assembly assembly) =>
        assembly.GetTypes().Where(type =>
            type is { IsClass: true, IsAbstract: false, IsGenericTypeDefinition: false }
            && !type.IsDefined(typeof(CompilerGeneratedAttribute), inherit: false));
}
