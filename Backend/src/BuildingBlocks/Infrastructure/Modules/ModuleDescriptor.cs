using System.Reflection;

namespace Service.Kanban.Study.BuildingBlocks.Infrastructure.Modules;

public sealed record ModuleDescriptor(
    string Name,
    string Schema,
    Assembly DomainAssembly,
    Assembly ApplicationAssembly,
    Assembly InfrastructureAssembly,
    bool IsTenantScoped = false);
