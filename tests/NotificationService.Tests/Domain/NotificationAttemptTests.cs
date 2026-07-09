using FluentAssertions;
using NotificationService.Domain.Entities;
using NotificationService.Domain.Enums;
using NotificationService.Domain.Exceptions;

using Clock = NotificationService.Domain.Abstractions.IClock;

namespace NotificationService.Tests.Domain;

public class NotificationAttemptTests
{
    private readonly Clock _clock = TestClock.Create();

    [Fact]
    public void Create_WithValidData_ShouldInitializeCorrectly()
    {
        var notificationId = Guid.NewGuid();
        var attempt = new NotificationAttempt(
            notificationId, 1, DeliveryResult.Success, 150, null, _clock);

        attempt.NotificationId.Should().Be(notificationId);
        attempt.AttemptNumber.Should().Be(1);
        attempt.Result.Should().Be(DeliveryResult.Success);
        attempt.DurationMs.Should().Be(150);
        attempt.Id.Should().NotBeEmpty();
    }

    [Fact]
    public void Create_WithErrorMessage_ShouldStoreIt()
    {
        var attempt = new NotificationAttempt(
            Guid.NewGuid(), 1, DeliveryResult.Failure, 100, "SIM error", _clock);

        attempt.ErrorMessage.Should().Be("SIM error");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Create_WithInvalidAttemptNumber_ShouldThrow(int attemptNumber)
    {
        Action act = () => new NotificationAttempt(
            Guid.NewGuid(), attemptNumber, DeliveryResult.Success, 100, null, _clock);

        act.Should().Throw<NotificationDomainException>();
    }
}
