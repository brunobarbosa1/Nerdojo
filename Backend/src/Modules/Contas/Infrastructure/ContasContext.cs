using Service.Kanban.Study.BuildingBlocks.Infrastructure.Data;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Modules;
using Service.Kanban.Study.Modules.Contas.Infrastructure.Credenciais;
using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Service.Kanban.Study.Modules.Contas.Infrastructure;

internal sealed class ContasContext(DbContextOptions<ContasContext> options, ModuleDescriptor module)
    : ModuleDbContext(options, module), IDataProtectionKeyContext
{
    public DbSet<Service.Kanban.Study.Modules.Contas.Domain.Contas.Conta> Contas =>
        Set<Service.Kanban.Study.Modules.Contas.Domain.Contas.Conta>();

    public DbSet<Credencial> Credenciais => Set<Credencial>();

    public DbSet<DataProtectionKey> DataProtectionKeys => Set<DataProtectionKey>();
}
