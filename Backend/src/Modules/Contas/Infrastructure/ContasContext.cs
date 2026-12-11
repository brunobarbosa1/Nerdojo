using Service.Kanban.Study.BuildingBlocks.Infrastructure.Data;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Modules;
using Microsoft.EntityFrameworkCore;

namespace Service.Kanban.Study.Modules.Contas.Infrastructure;

internal sealed class ContasContext(DbContextOptions<ContasContext> options, ModuleDescriptor module)
    : ModuleDbContext(options, module)
{
}
