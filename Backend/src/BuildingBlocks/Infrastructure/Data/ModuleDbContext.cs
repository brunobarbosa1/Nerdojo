using System.Linq.Expressions;
using Service.Kanban.Study.BuildingBlocks.Application.Tenancy;
using Service.Kanban.Study.BuildingBlocks.Domain;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Modules;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Tenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Service.Kanban.Study.BuildingBlocks.Infrastructure.Data;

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
        modelBuilder.ApplyConfigurationsFromAssembly(GetType().Assembly);

        if (_module.IsTenantScoped)
        {
            ApplyTenantScoping(modelBuilder);
        }
    }

    private void ApplyTenantScoping(ModelBuilder modelBuilder)
    {
        var tenantEntityTypes = modelBuilder.Model.GetEntityTypes()
            .Where(entityType => entityType.BaseType is null && !entityType.IsOwned())
            .ToList();

        foreach (var entityType in tenantEntityTypes)
        {
            var entity = modelBuilder.Entity(entityType.ClrType);
            entity.Property<Guid>(TenantIdProperty).HasColumnName(TenantIdColumn).IsRequired();
            entity.HasIndex(TenantIdProperty);
            entity.HasQueryFilter(BuildTenantFilter(entityType.ClrType));
        }
    }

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

        foreach (var entry in AddedEntriesIncludingThoseReachableOnlyThroughNavigations())
        {
            if (entry.Metadata.FindProperty(TenantIdProperty) is null)
            {
                continue;
            }

            entry.Property(TenantIdProperty).CurrentValue = CurrentTenantId;
        }
    }

    private IEnumerable<EntityEntry> AddedEntriesIncludingThoseReachableOnlyThroughNavigations()
    {
        ChangeTracker.DetectChanges();
        return ChangeTracker.Entries().Where(entry => entry.State == EntityState.Added).ToList();
    }
}
