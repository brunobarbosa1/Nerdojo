using Service.Kanban.Study.BuildingBlocks.Infrastructure.Data;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Modules;
using Microsoft.EntityFrameworkCore;

namespace Service.Kanban.Study.Modules.Quadro.Infrastructure;

internal sealed class QuadroContext(DbContextOptions<QuadroContext> options, ModuleDescriptor module)
    : ModuleDbContext(options, module)
{
    public DbSet<Service.Kanban.Study.Modules.Quadro.Domain.Tags.Tag> Tags =>
        Set<Service.Kanban.Study.Modules.Quadro.Domain.Tags.Tag>();

    public DbSet<Service.Kanban.Study.Modules.Quadro.Domain.Cartoes.Cartao> Cartoes =>
        Set<Service.Kanban.Study.Modules.Quadro.Domain.Cartoes.Cartao>();
}
