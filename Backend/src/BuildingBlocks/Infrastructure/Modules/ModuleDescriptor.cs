using System.Reflection;

namespace Service.Kanban.Study.BuildingBlocks.Infrastructure.Modules;

/// Identifies a module inside its own composition root: name, database schema and its assemblies.
/// IsTenantScoped (ADR 0033): every aggregate of the module belongs to a tenant. The module then refuses
/// requests without a tenant, filters and stamps tenant_id in EF Core, and its v_* views filter by tenant.
public sealed record ModuleDescriptor(
    string Name,
    string Schema,
    Assembly DomainAssembly,
    Assembly ApplicationAssembly,
    Assembly InfrastructureAssembly,
    bool IsTenantScoped = false);
