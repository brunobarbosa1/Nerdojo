using System.Reflection;
using System.Runtime.ExceptionServices;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Tenancy;

namespace Service.Kanban.Study.BuildingBlocks.Testing.Integration;

/// Wraps a module facade so every call runs as the tenant returned by currentTenant (ADR 0033),
/// the same way TenantResolutionMiddleware does for the API.
/// <c>CatalogModule = TenantScopedFacade.Create&lt;ICatalogModule&gt;(new CatalogModuleFacade(), () => TenantId);</c>.
public static class TenantScopedFacade
{
    public static TFacade Create<TFacade>(TFacade inner, Func<Guid?> currentTenant)
        where TFacade : class
    {
        var proxy = DispatchProxy.Create<TFacade, TenantScopedFacadeProxy<TFacade>>();
        ((TenantScopedFacadeProxy<TFacade>)(object)proxy).Initialize(inner, currentTenant);
        return proxy;
    }
}

/// Not for direct use: see TenantScopedFacade. Public only because DispatchProxy requires it.
public class TenantScopedFacadeProxy<TFacade> : DispatchProxy
    where TFacade : class
{
    private TFacade? _inner;
    private Func<Guid?>? _currentTenant;

    internal void Initialize(TFacade inner, Func<Guid?> currentTenant)
    {
        _inner = inner;
        _currentTenant = currentTenant;
    }

    /// The async call starts inside the tenant scope; its continuations keep the captured tenant
    /// after the scope is disposed here, exactly like a request in the API.
    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
    {
        ArgumentNullException.ThrowIfNull(targetMethod);

        using (TenantScope.Begin(_currentTenant!()))
        {
            try
            {
                return targetMethod.Invoke(_inner, args);
            }
            catch (TargetInvocationException exception) when (exception.InnerException is not null)
            {
                ExceptionDispatchInfo.Capture(exception.InnerException).Throw();
                throw;
            }
        }
    }
}
