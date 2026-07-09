using FluentAssertions;
using Moq;
using Microsoft.Extensions.Logging;
using NotificationService.Application.Abstractions;
using NotificationService.Application.Services;
using NotificationService.Domain.Abstractions;
using NotificationService.Domain.Entities;
using NotificationService.Domain.Enums;

namespace NotificationService.Tests.Application;

public class DeadLetterServiceTests
{
    private readonly Mock<IDeadLetterRepository> _deadLetterRepo = new();
    private readonly IClock _clock = TestClock.Create();
    private readonly Mock<ILogger<DeadLetterService>> _logger = new();

    [Fact]
    public async Task MoveToDeadLetterAsync_ShouldCreateDeadLetterAndMarkFailed()
    {
        var notification = new Notification(
            "ext-dlq", NotificationChannel.Sms, "+1234567890",
            "body", 3, null, _clock);
        notification.IncrementRetry(_clock);
        notification.IncrementRetry(_clock);
        notification.IncrementRetry(_clock);

        var service = new DeadLetterService(_deadLetterRepo.Object, _clock, _logger.Object);

        await service.MoveToDeadLetterAsync(notification, "Simulated failure", CancellationToken.None);

        notification.Status.Should().Be(NotificationStatus.Failed);

        _deadLetterRepo.Verify(
            r => r.AddAsync(It.Is<DeadLetter>(d =>
                d.NotificationId == notification.Id &&
                d.TotalAttempts == 3),
                It.IsAny<CancellationToken>()),
            Times.Once);

        _deadLetterRepo.Verify(
            r => r.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
