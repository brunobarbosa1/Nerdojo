using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Service.Kanban.Study.BuildingBlocks.Infrastructure.Outbox;

internal sealed class OutboxMessageEntityTypeConfiguration : IEntityTypeConfiguration<OutboxMessage>
{
    public void Configure(EntityTypeBuilder<OutboxMessage> builder)
    {
        builder.ToTable("outbox_messages");
        builder.HasKey(message => message.Id);
        builder.Property(message => message.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(message => message.OccurredOn).HasColumnName("occurred_on");
        builder.Property(message => message.Type).HasColumnName("type");
        builder.Property(message => message.Data).HasColumnName("data").HasColumnType("jsonb");
        builder.Property(message => message.TenantId).HasColumnName("tenant_id");
        builder.Property(message => message.ProcessedDate).HasColumnName("processed_date");
        builder.Property(message => message.Error).HasColumnName("error");
        builder.Property(message => message.Attempts).HasColumnName("attempts");
    }
}
