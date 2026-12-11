namespace Service.Kanban.Study.BuildingBlocks.Application.Tenancy;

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
