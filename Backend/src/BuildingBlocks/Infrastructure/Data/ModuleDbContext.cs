using System.Linq.Expressions;
using Service.Kanban.Study.BuildingBlocks.Application.Tenancy;
using Service.Kanban.Study.BuildingBlocks.Domain;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.InternalCommands;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Modules;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Outbox;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Tenancy;
using Microsoft.EntityFrameworkCore;

namespace Service.Kanban.Study.BuildingBlocks.Infrastructure.Data;

/// Base DbContext of every module (write model only, ADR 0010/0018):
/// - every table lives in the module schema;
/// - typed ids are converted to uuid automatically;
/// - outbox and internal command tables are mapped;
/// - IEntityTypeConfiguration classes of the module's Infrastructure assembly are applied;
/// - tenant-scoped modules (ADR 0033): every entity that is not owned gets a "TenantId" shadow property
///   (column tenant_id), a query filter on the current tenant, and the tenant stamped on insert.
///   The domain model never sees the tenant.
public abstract class ModuleDbContext : DbContext
{
    public const string TenantIdProperty = "TenantId";

    public const string TenantIdColumn = "tenant_id";

    private readonly ModuleDescriptor _module;

    protected ModuleDbContext(DbContextOptions options, ModuleDescriptor module)
        : base(options)
    {
        _module = module;
    }

    /// Read by the query filters at query time (EF parameterizes members of the context instance).
    /// No tenant means the query must not run at all. Not meant to be used by module code.
    public Guid CurrentTenantId => TenantScope.Current ?? throw new TenantNotResolvedException(_module.Name);

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        StampTenantOnAddedEntities();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        StampTenantOnAddedEntities();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        var typedIdTypes = _module.DomainAssembly.GetTypes()
            .Where(type => type is { IsClass: true, IsAbstract: false } && type.IsSubclassOf(typeof(TypedIdValueBase)));

        foreach (var typedIdType in typedIdTypes)
        {
            configurationBuilder
                .Properties(typedIdType)
                .HaveConversion(typeof(TypedIdValueConverter<>).MakeGenericType(typedIdType));
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(_module.Schema);
        modelBuilder.ApplyConfiguration(new OutboxMessageEntityTypeConfiguration());
        modelBuilder.ApplyConfiguration(new InternalCommandEntityTypeConfiguration());
        modelBuilder.ApplyConfigurationsFromAssembly(GetType().Assembly);

        if (_module.IsTenantScoped)
        {
            ApplyTenantScoping(modelBuilder);
        }
    }

    private static bool IsInfrastructureTable(Type clrType) =>
        clrType == typeof(OutboxMessage) || clrType == typeof(InternalCommand);

    private void ApplyTenantScoping(ModelBuilder modelBuilder)
    {
        var tenantEntityTypes = modelBuilder.Model.GetEntityTypes()
            .Where(entityType => entityType.BaseType is null && !entityType.IsOwned() && !IsInfrastructureTable(entityType.ClrType))
            .ToList();

        foreach (var entityType in tenantEntityTypes)
        {
            var entity = modelBuilder.Entity(entityType.ClrType);
            entity.Property<Guid>(TenantIdProperty).HasColumnName(TenantIdColumn).IsRequired();
            entity.HasIndex(TenantIdProperty);
            entity.HasQueryFilter(BuildTenantFilter(entityType.ClrType));
        }
    }

    /// entity => EF.Property&lt;Guid&gt;(entity, "TenantId") == this.CurrentTenantId.
    private LambdaExpression BuildTenantFilter(Type entityClrType)
    {
        var entity = Expression.Parameter(entityClrType, "entity");
        var tenantIdOfEntity = Expression.Call(
            typeof(EF),
            nameof(EF.Property),
            [typeof(Guid)],
            entity,
            Expression.Constant(TenantIdProperty));
        var currentTenantId = Expression.Property(Expression.Constant(this), nameof(CurrentTenantId));

        return Expression.Lambda(Expression.Equal(tenantIdOfEntity, currentTenantId), entity);
    }

    private void StampTenantOnAddedEntities()
    {
        if (!_module.IsTenantScoped)
        {
            return;
        }

        // Entities reachable only through navigations are found by DetectChanges, which SaveChanges would run later.
        ChangeTracker.DetectChanges();

        foreach (var entry in ChangeTracker.Entries().Where(entry => entry.State == EntityState.Added))
        {
            if (entry.Metadata.FindProperty(TenantIdProperty) is null)
            {
                continue;
            }

            entry.Property(TenantIdProperty).CurrentValue = CurrentTenantId;
        }
    }
}
