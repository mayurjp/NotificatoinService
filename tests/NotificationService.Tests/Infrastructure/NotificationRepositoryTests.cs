using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using NotificationService.Domain.Entities;
using NotificationService.Domain.Enums;
using NotificationService.Infrastructure.Persistence;
using NotificationService.Infrastructure.Repositories;
using Clock = NotificationService.Domain.Abstractions.IClock;

namespace NotificationService.Tests.Infrastructure;

public class NotificationRepositoryTests
{
    private readonly Clock _clock = TestClock.Create();

    private NotificationDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<NotificationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new NotificationDbContext(options);
    }

    [Fact]
    public async Task AddAndRetrieve_ShouldPersistNotification()
    {
        using var context = CreateContext();
        var repository = new NotificationRepository(context);

        var notification = new Notification(
            "ext-repo-1", NotificationChannel.Email, "user@example.com",
            "test body", 3, null, _clock);

        await repository.AddAsync(notification, CancellationToken.None);
        await repository.SaveChangesAsync(CancellationToken.None);

        var retrieved = await repository.GetByIdAsync(notification.Id, CancellationToken.None);

        retrieved.Should().NotBeNull();
        retrieved!.ExternalId.Should().Be("ext-repo-1");
        retrieved.Channel.Should().Be(NotificationChannel.Email);
        retrieved.Status.Should().Be(NotificationStatus.Pending);
    }

    [Fact]
    public async Task GetByExternalId_ShouldReturnCorrectNotification()
    {
        using var context = CreateContext();
        var repository = new NotificationRepository(context);

        var notification = new Notification(
            "unique-ext-id", NotificationChannel.Sms, "+123", "body", 3, null, _clock);

        await repository.AddAsync(notification, CancellationToken.None);
        await repository.SaveChangesAsync(CancellationToken.None);

        var result = await repository.GetByExternalIdAsync("unique-ext-id", CancellationToken.None);

        result.Should().NotBeNull();
        result!.Recipient.Should().Be("+123");
    }

    [Fact]
    public async Task GetByExternalId_WhenNotFound_ShouldReturnNull()
    {
        using var context = CreateContext();
        var repository = new NotificationRepository(context);

        var result = await repository.GetByExternalIdAsync("nonexistent", CancellationToken.None);

        result.Should().BeNull();
    }

    [Fact]
    public async Task Update_ShouldChangeStatus()
    {
        using var context = CreateContext();
        var repository = new NotificationRepository(context);

        var notification = new Notification(
            "ext-update", NotificationChannel.Email, "user@example.com",
            "body", 3, null, _clock);

        await repository.AddAsync(notification, CancellationToken.None);
        await repository.SaveChangesAsync(CancellationToken.None);

        notification.MarkProcessing(_clock);
        await repository.UpdateAsync(notification, CancellationToken.None);
        await repository.SaveChangesAsync(CancellationToken.None);

        var updated = await repository.GetByIdAsync(notification.Id, CancellationToken.None);
        updated!.Status.Should().Be(NotificationStatus.Processing);
    }
}
