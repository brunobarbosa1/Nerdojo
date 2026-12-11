using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Service.Kanban.Study.BuildingBlocks.Infrastructure.InternalCommands;

internal sealed class InternalCommandEntityTypeConfiguration : IEntityTypeConfiguration<InternalCommand>
{
    public void Configure(EntityTypeBuilder<InternalCommand> builder)
    {
        builder.ToTable("internal_commands");
        builder.HasKey(command => command.Id);
        builder.Property(command => command.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(command => command.EnqueueDate).HasColumnName("enqueue_date");
        builder.Property(command => command.Type).HasColumnName("type");
        builder.Property(command => command.Data).HasColumnName("data").HasColumnType("jsonb");
        builder.Property(command => command.ProcessedDate).HasColumnName("processed_date");
        builder.Property(command => command.Error).HasColumnName("error");
        builder.Property(command => command.Attempts).HasColumnName("attempts");
    }
}
