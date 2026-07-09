using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NotificationService.Domain.Entities;

namespace NotificationService.Infrastructure.Persistence.Configurations;

public class DeadLetterConfiguration : IEntityTypeConfiguration<DeadLetter>
{
    public void Configure(EntityTypeBuilder<DeadLetter> builder)
    {
        builder.ToTable("DeadLetters");

        builder.HasKey(d => d.Id);

        builder.HasIndex(d => d.NotificationId);

        builder.Property(d => d.OriginalChannel).IsRequired().HasConversion<string>().HasMaxLength(20);
        builder.Property(d => d.OriginalRecipient).IsRequired().HasMaxLength(512);
        builder.Property(d => d.OriginalBody).IsRequired();
        builder.Property(d => d.FinalError).HasMaxLength(2048);
        builder.Property(d => d.DeadLetteredAtUtc).IsRequired();
    }
}
