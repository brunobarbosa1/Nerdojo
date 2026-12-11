namespace Service.Kanban.Study.BuildingBlocks.Application.Tenancy;

/// A tenant-scoped module was called without a tenant (missing "tenant_id" claim, or background
/// processing of a message stored without one). Mapped to HTTP 403. Never caught to "continue anyway".
public sealed class TenantNotResolvedException : InvalidOperationException
{
    public TenantNotResolvedException()
        : base("The current operation requires a tenant, but none was resolved.")
    {
    }

    public TenantNotResolvedException(string moduleName)
        : base($"Module '{moduleName}' is tenant-scoped, but no tenant was resolved for the current operation.")
    {
    }
}
