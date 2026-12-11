namespace Service.Kanban.Study.BuildingBlocks.Infrastructure.Tenancy;

public static class TenantScope
{
    private static readonly AsyncLocal<Guid?> CurrentTenant = new();

    public static Guid? Current => CurrentTenant.Value;

    public static IDisposable Begin(Guid? tenantId)
    {
        var previous = CurrentTenant.Value;
        CurrentTenant.Value = tenantId;

        return new Restore(previous);
    }

    private sealed class Restore(Guid? previous) : IDisposable
    {
        private bool _disposed;

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            CurrentTenant.Value = previous;
            _disposed = true;
        }
    }
}
