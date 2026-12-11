using Service.Kanban.Study.BuildingBlocks.Infrastructure.Data;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Modules;
using Service.Kanban.Study.Modules.Catalog.Domain.Products;
using Microsoft.EntityFrameworkCore;

namespace Service.Kanban.Study.Modules.Catalog.Infrastructure;

/// Write model of the module. One DbSet per aggregate root (child entities are owned).
/// Schema, typed id conversions and tenant scoping (ADR 0033) come from the ModuleDescriptor.
internal sealed class CatalogContext(DbContextOptions<CatalogContext> options, ModuleDescriptor module)
    : ModuleDbContext(options, module)
{
    public DbSet<Product> Products => Set<Product>();
}
