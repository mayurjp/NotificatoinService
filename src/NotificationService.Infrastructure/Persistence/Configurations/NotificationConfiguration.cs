using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NotificationService.Domain.Entities;

namespace NotificationService.Infrastructure.Persistence.Configurations;

public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> builder)
    {
        builder.ToTable("Notifications");

        builder.HasKey(n => n.Id);

        builder.HasIndex(n => n.ExternalId).IsUnique();

        builder.Property(n => n.ExternalId).IsRequired().HasMaxLength(256);
        builder.Property(n => n.Channel).IsRequired().HasConversion<string>().HasMaxLength(20);
        builder.Property(n => n.Recipient).IsRequired().HasMaxLength(512);
        builder.Property(n => n.Subject).HasMaxLength(512);
        builder.Property(n => n.Body).IsRequired();
        builder.Property(n => n.Status).IsRequired().HasConversion<string>().HasMaxLength(20);
        builder.Property(n => n.CreatedAtUtc).IsRequired();
        builder.Property(n => n.UpdatedAtUtc).IsRequired();

        builder.HasMany(n => n.Attempts)
            .WithOne()
            .HasForeignKey(a => a.NotificationId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
