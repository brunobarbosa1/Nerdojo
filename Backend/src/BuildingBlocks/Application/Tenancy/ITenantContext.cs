namespace Service.Kanban.Study.BuildingBlocks.Application.Tenancy;

public interface ITenantContext
{
    Guid TenantId { get; }

    bool IsResolved { get; }
}
