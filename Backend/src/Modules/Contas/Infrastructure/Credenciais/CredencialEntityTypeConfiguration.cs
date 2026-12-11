using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Service.Kanban.Study.Modules.Contas.Infrastructure.Credenciais;

internal sealed class CredencialEntityTypeConfiguration : IEntityTypeConfiguration<Credencial>
{
    public void Configure(EntityTypeBuilder<Credencial> builder)
    {
        builder.ToTable("credenciais");

        builder.HasKey(credencial => credencial.Id);
        builder.Property(credencial => credencial.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(credencial => credencial.UserName).HasColumnName("user_name").HasMaxLength(256);
        builder.Property(credencial => credencial.NormalizedUserName).HasColumnName("normalized_user_name").HasMaxLength(256);
        builder.Property(credencial => credencial.Email).HasColumnName("email").HasMaxLength(256);
        builder.Property(credencial => credencial.NormalizedEmail).HasColumnName("normalized_email").HasMaxLength(256);
        builder.Property(credencial => credencial.EmailConfirmed).HasColumnName("email_confirmed");
        builder.Property(credencial => credencial.PasswordHash).HasColumnName("password_hash");
        builder.Property(credencial => credencial.SecurityStamp).HasColumnName("security_stamp");
        builder.Property(credencial => credencial.ConcurrencyStamp).HasColumnName("concurrency_stamp").IsConcurrencyToken();
        builder.Property(credencial => credencial.PhoneNumber).HasColumnName("phone_number");
        builder.Property(credencial => credencial.PhoneNumberConfirmed).HasColumnName("phone_number_confirmed");
        builder.Property(credencial => credencial.TwoFactorEnabled).HasColumnName("two_factor_enabled");
        builder.Property(credencial => credencial.LockoutEnd).HasColumnName("lockout_end");
        builder.Property(credencial => credencial.LockoutEnabled).HasColumnName("lockout_enabled");
        builder.Property(credencial => credencial.AccessFailedCount).HasColumnName("access_failed_count");
    }
}
