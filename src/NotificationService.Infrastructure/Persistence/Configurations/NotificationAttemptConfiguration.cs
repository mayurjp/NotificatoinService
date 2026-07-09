using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NotificationService.Domain.Entities;

namespace NotificationService.Infrastructure.Persistence.Configurations;

public class NotificationAttemptConfiguration : IEntityTypeConfiguration<NotificationAttempt>
{
    public void Configure(EntityTypeBuilder<NotificationAttempt> builder)
    {
        builder.ToTable("NotificationAttempts");

        builder.HasKey(a => a.Id);

        builder.HasIndex(a => a.NotificationId);

        builder.Property(a => a.Result).IsRequired().HasConversion<string>().HasMaxLength(20);
        builder.Property(a => a.ErrorMessage).HasMaxLength(2048);
        builder.Property(a => a.AttemptedAtUtc).IsRequired();
    }
}
