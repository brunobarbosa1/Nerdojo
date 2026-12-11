using Service.Kanban.Study.BuildingBlocks.Infrastructure.Data;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Modules;
using Microsoft.EntityFrameworkCore;

namespace Service.Kanban.Study.Modules.Quadro.Infrastructure;

internal sealed class QuadroContext(DbContextOptions<QuadroContext> options, ModuleDescriptor module)
    : ModuleDbContext(options, module)
{
}
