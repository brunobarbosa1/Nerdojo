using Service.Kanban.Study.BuildingBlocks.Infrastructure.Data;
using Service.Kanban.Study.Modules.Quadro.Domain.Cartoes;
using Service.Kanban.Study.Modules.Quadro.Domain.Tags;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Service.Kanban.Study.Modules.Quadro.Infrastructure.Domain.Cartoes;

internal sealed class CartaoEntityTypeConfiguration : IEntityTypeConfiguration<Cartao>
{
    public void Configure(EntityTypeBuilder<Cartao> builder)
    {
        builder.ToTable("cartoes");

        builder.HasKey(cartao => cartao.Id);
        builder.Property(cartao => cartao.Id).HasColumnName("id").ValueGeneratedNever();

        builder.Property<string>("_titulo").HasColumnName("titulo").HasMaxLength(100).IsRequired();
        builder.Property<string?>("_descricao").HasColumnName("descricao").HasMaxLength(2000);
        builder.Property<Coluna>("_coluna").HasColumnName("coluna").HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.OwnsOne<Posicao>("_posicao", posicao =>
        {
            posicao.Property(valor => valor.Valor)
                .HasColumnName("posicao")
                .HasMaxLength(Posicao.TamanhoMaximo)
                .UseCollation("C")
                .IsRequired();
        });
        builder.Navigation("_posicao").IsRequired();
        builder.Property<DateTime>("_criadoEm").HasColumnName("criado_em").IsRequired();
        builder.Property<DateTime>("_movidoEm").HasColumnName("movido_em").IsRequired();
        builder.PrimitiveCollection<List<TagId>>("_tagIds")
            .HasColumnName("tag_ids")
            .HasColumnType("uuid[]")
            .IsRequired()
            .ElementType(tagId => tagId.HasConversion<TypedIdValueConverter<TagId>>());
    }
}
