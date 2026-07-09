using FluentAssertions;
using NotificationService.Domain.Entities;
using NotificationService.Domain.Enums;

using Clock = NotificationService.Domain.Abstractions.IClock;

namespace NotificationService.Tests.Domain;

public class DeadLetterTests
{
    private readonly Clock _clock = TestClock.Create();

    [Fact]
    public void Create_ShouldCaptureNotificationState()
    {
        var notification = new Notification(
            "ext-456", NotificationChannel.Sms, "+1234567890",
            "Your code is 1234", maxRetries: 3, null, _clock);

        notification.IncrementRetry(_clock);
        notification.IncrementRetry(_clock);
        notification.IncrementRetry(_clock);

        var deadLetter = new DeadLetter(notification, "Max retries exhausted", _clock);

        deadLetter.NotificationId.Should().Be(notification.Id);
        deadLetter.OriginalChannel.Should().Be(NotificationChannel.Sms);
        deadLetter.OriginalRecipient.Should().Be("+1234567890");
        deadLetter.OriginalBody.Should().Be("Your code is 1234");
        deadLetter.TotalAttempts.Should().Be(3);
        deadLetter.FinalError.Should().Be("Max retries exhausted");
        deadLetter.Id.Should().NotBeEmpty();
    }
}
