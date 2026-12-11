using System.Reflection;
using System.Runtime.ExceptionServices;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Tenancy;

namespace Service.Kanban.Study.BuildingBlocks.Testing.Integration;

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
