using Service.Kanban.Study.Modules.Contas.Domain.Contas;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Service.Kanban.Study.Modules.Contas.Infrastructure.Domain.Contas;

internal sealed class ContaEntityTypeConfiguration : IEntityTypeConfiguration<Conta>
{
    public void Configure(EntityTypeBuilder<Conta> builder)
    {
        builder.ToTable("contas");

        builder.HasKey(conta => conta.Id);
        builder.Property(conta => conta.Id).HasColumnName("id").ValueGeneratedNever();

        builder.Property<string>("_nome").HasColumnName("nome").HasMaxLength(80).IsRequired();
        builder.Property<string>("_email").HasColumnName("email").HasMaxLength(254).IsRequired();
        builder.Property<DateTime>("_criadaEm").HasColumnName("criada_em").IsRequired();
    }
}
