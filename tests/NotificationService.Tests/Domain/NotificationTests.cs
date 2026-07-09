using FluentAssertions;
using NotificationService.Domain.Entities;
using NotificationService.Domain.Enums;
using NotificationService.Domain.Exceptions;

using Clock = NotificationService.Domain.Abstractions.IClock;

namespace NotificationService.Tests.Domain;

public class NotificationTests
{
    private readonly Clock _clock = TestClock.Create();

    [Fact]
    public void Create_WithValidData_ShouldInitializeCorrectly()
    {
        var notification = new Notification(
            "ext-123",
            NotificationChannel.Email,
            "user@example.com",
            "Hello World",
            maxRetries: 3,
            subject: "Test",
            clock: _clock);

        notification.ExternalId.Should().Be("ext-123");
        notification.Channel.Should().Be(NotificationChannel.Email);
        notification.Recipient.Should().Be("user@example.com");
        notification.Body.Should().Be("Hello World");
        notification.Subject.Should().Be("Test");
        notification.Status.Should().Be(NotificationStatus.Pending);
        notification.RetryCount.Should().Be(0);
        notification.MaxRetries.Should().Be(3);
        notification.Id.Should().NotBeEmpty();
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Create_WithInvalidExternalId_ShouldThrow(string? externalId)
    {
        Action act = () => new Notification(
            externalId!,
            NotificationChannel.Email,
            "user@example.com",
            "body",
            maxRetries: 3,
            subject: null,
            clock: _clock);

        act.Should().Throw<NotificationDomainException>();
    }

    [Fact]
    public void MarkProcessing_ShouldUpdateStatus()
    {
        var notification = CreateValidNotification();

        notification.MarkProcessing(_clock);

        notification.Status.Should().Be(NotificationStatus.Processing);
    }

    [Fact]
    public void MarkDelivered_ShouldUpdateStatus()
    {
        var notification = CreateValidNotification();

        notification.MarkDelivered(_clock);

        notification.Status.Should().Be(NotificationStatus.Delivered);
    }

    [Fact]
    public void MarkFailed_ShouldUpdateStatus()
    {
        var notification = CreateValidNotification();

        notification.MarkFailed(_clock);

        notification.Status.Should().Be(NotificationStatus.Failed);
    }

    [Fact]
    public void IncrementRetry_ShouldIncreaseCount()
    {
        var notification = CreateValidNotification();

        notification.IncrementRetry(_clock);

        notification.RetryCount.Should().Be(1);
    }

    [Fact]
    public void CanRetry_WhenBelowMax_ShouldReturnTrue()
    {
        var notification = CreateValidNotification(maxRetries: 3);
        notification.IncrementRetry(_clock);

        notification.CanRetry().Should().BeTrue();
    }

    [Fact]
    public void CanRetry_WhenAtMax_ShouldReturnFalse()
    {
        var notification = CreateValidNotification(maxRetries: 1);
        notification.IncrementRetry(_clock);

        notification.CanRetry().Should().BeFalse();
    }

    private Notification CreateValidNotification(int maxRetries = 3) =>
        new("ext-123", NotificationChannel.Email, "user@example.com",
            "body", maxRetries, null, _clock);
}
