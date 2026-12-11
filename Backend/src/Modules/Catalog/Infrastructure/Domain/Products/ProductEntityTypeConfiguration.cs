using Service.Kanban.Study.Modules.Catalog.Domain.Products;
using Service.Kanban.Study.Modules.Catalog.Domain.SharedKernel;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Service.Kanban.Study.Modules.Catalog.Infrastructure.Domain.Products;

/// Maps private fields by name (the domain exposes no setters), value objects as owned types,
/// child entities as owned collections, everything in snake_case (ADR 0018).
internal sealed class ProductEntityTypeConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("products");

        builder.HasKey(product => product.Id);
        builder.Property(product => product.Id).HasColumnName("id").ValueGeneratedNever();

        builder.Property<string>("_name").HasColumnName("name");
        builder.Property<DateTime>("_createdAt").HasColumnName("created_at");

        builder.OwnsOne<Sku>("_sku", sku =>
        {
            sku.Property(value => value.Value).HasColumnName("sku");
        });

        builder.OwnsOne<Money>("_price", price =>
        {
            price.Property(money => money.Amount).HasColumnName("price_amount");
            price.Property(money => money.Currency).HasColumnName("price_currency");
        });

        builder.OwnsOne<ProductStatus>("_status", status =>
        {
            status.Property(value => value.Value).HasColumnName("status");
        });

        builder.OwnsMany<PriceChange>("_priceChanges", priceChange =>
        {
            priceChange.ToTable("product_price_changes");
            priceChange.WithOwner().HasForeignKey("ProductId");
            priceChange.Property<ProductId>("ProductId").HasColumnName("product_id");

            priceChange.Property<PriceChangeId>("Id").HasColumnName("id").ValueGeneratedNever();
            priceChange.HasKey("Id");

            priceChange.Property<DateTime>("_changedAt").HasColumnName("changed_at");

            priceChange.OwnsOne<Money>("_oldPrice", price =>
            {
                price.Property(money => money.Amount).HasColumnName("old_price_amount");
                price.Property(money => money.Currency).HasColumnName("old_price_currency");
            });

            priceChange.OwnsOne<Money>("_newPrice", price =>
            {
                price.Property(money => money.Amount).HasColumnName("new_price_amount");
                price.Property(money => money.Currency).HasColumnName("new_price_currency");
            });
        });
    }
}
