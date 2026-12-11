namespace Service.Kanban.Study.BuildingBlocks.Infrastructure.Tenancy;

/// Ambient tenant of the current async flow (ADR 0033). AsyncLocal, so it flows from the HTTP request
/// (or the processed message) through the module facade, the command pipeline, EF Core, Dapper and the
/// in-memory events bus, across module boundaries, without being passed around.
///
/// Set only at the edges:
/// - host: TenantResolutionMiddleware, from the "tenant_id" claim;
/// - background processing: outbox, inbox and internal command processors, from the row's tenant_id;
/// - tests: TestBase.AsTenant(...).
public static class TenantScope
{
    private static readonly AsyncLocal<Guid?> CurrentTenant = new();

    public static Guid? Current => CurrentTenant.Value;

    /// Runs the rest of the flow as tenantId (null = no tenant). Dispose to restore the previous one.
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
