using Service.Kanban.Study.BuildingBlocks.Infrastructure.Data;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Modules;
using Service.Kanban.Study.Modules.Contas.Infrastructure.Credenciais;
using Microsoft.EntityFrameworkCore;

namespace Service.Kanban.Study.Modules.Contas.Infrastructure;

internal sealed class ContasContext(DbContextOptions<ContasContext> options, ModuleDescriptor module)
    : ModuleDbContext(options, module)
{
    public DbSet<Service.Kanban.Study.Modules.Contas.Domain.Contas.Conta> Contas =>
        Set<Service.Kanban.Study.Modules.Contas.Domain.Contas.Conta>();

    public DbSet<Credencial> Credenciais => Set<Credencial>();
}
