using Service.Kanban.Study.Modules.Quadro.Domain.Tags;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Service.Kanban.Study.Modules.Quadro.Infrastructure.Domain.Tags;

internal sealed class TagEntityTypeConfiguration : IEntityTypeConfiguration<Tag>
{
    public void Configure(EntityTypeBuilder<Tag> builder)
    {
        builder.ToTable("tags");

        builder.HasKey(tag => tag.Id);
        builder.Property(tag => tag.Id).HasColumnName("id").ValueGeneratedNever();

        builder.Property<string>("_nome").HasColumnName("nome").HasMaxLength(30).IsRequired();
        builder.OwnsOne<Cor>("_cor", cor =>
        {
            cor.Property(valor => valor.Valor).HasColumnName("cor").HasMaxLength(20).IsRequired();
        });
        builder.Navigation("_cor").IsRequired();
    }
}
