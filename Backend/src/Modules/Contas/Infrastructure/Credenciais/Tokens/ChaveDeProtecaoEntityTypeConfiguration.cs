using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Service.Kanban.Study.Modules.Contas.Infrastructure.Credenciais.Tokens;

internal sealed class ChaveDeProtecaoEntityTypeConfiguration : IEntityTypeConfiguration<DataProtectionKey>
{
    public void Configure(EntityTypeBuilder<DataProtectionKey> builder)
    {
        builder.ToTable("chaves_de_protecao");

        builder.HasKey(chave => chave.Id);
        builder.Property(chave => chave.Id).HasColumnName("id");
        builder.Property(chave => chave.FriendlyName).HasColumnName("friendly_name");
        builder.Property(chave => chave.Xml).HasColumnName("xml");
    }
}
