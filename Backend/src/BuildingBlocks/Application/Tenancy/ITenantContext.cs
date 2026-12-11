namespace Service.Kanban.Study.BuildingBlocks.Application.Tenancy;

/// The tenant (customer account) the current operation runs for (ADR 0033).
/// Resolved by the host from the "tenant_id" claim and, in background processing, from the message row.
/// Tenant-scoped modules never receive the tenant id from the client: they read it from here, when they
/// need it at all. Persistence (EF query filters, tenant_id stamping, v_* views) already uses it implicitly.
public interface ITenantContext
{
    /// The current tenant. Throws TenantNotResolvedException when there is none.
    Guid TenantId { get; }

    bool IsResolved { get; }
}
