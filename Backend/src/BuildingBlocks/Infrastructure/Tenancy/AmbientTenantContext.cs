using Service.Kanban.Study.BuildingBlocks.Application.Tenancy;

namespace Service.Kanban.Study.BuildingBlocks.Infrastructure.Tenancy;

internal sealed class AmbientTenantContext : ITenantContext
{
    public Guid TenantId => TenantScope.Current ?? throw new TenantNotResolvedException();

    public bool IsResolved => TenantScope.Current is not null;
}
