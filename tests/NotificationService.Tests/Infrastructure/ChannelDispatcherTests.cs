using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using NotificationService.Domain.Entities;
using NotificationService.Domain.Enums;
using NotificationService.Infrastructure.Dispatchers;
using NotificationService.Infrastructure.Options;
using Clock = NotificationService.Domain.Abstractions.IClock;

namespace NotificationService.Tests.Infrastructure;

public class ChannelDispatcherTests
{
    private readonly Clock _clock = TestClock.Create();

    [Fact]
    public void EmailDispatcher_ShouldHaveEmailChannel()
    {
        var options = Options.Create(new ChannelOptions());
        var logger = new Mock<ILogger<EmailDispatcher>>().Object;
        var dispatcher = new EmailDispatcher(logger, options);

        dispatcher.Channel.Should().Be(NotificationChannel.Email);
    }

    [Fact]
    public void SmsDispatcher_ShouldHaveSmsChannel()
    {
        var options = Options.Create(new ChannelOptions());
        var logger = new Mock<ILogger<SmsDispatcher>>().Object;
        var dispatcher = new SmsDispatcher(logger, options);

        dispatcher.Channel.Should().Be(NotificationChannel.Sms);
    }

    [Fact]
    public void PushNotificationDispatcher_ShouldHavePushChannel()
    {
        var options = Options.Create(new ChannelOptions());
        var logger = new Mock<ILogger<PushNotificationDispatcher>>().Object;
        var dispatcher = new PushNotificationDispatcher(logger, options);

        dispatcher.Channel.Should().Be(NotificationChannel.Push);
    }

    [Fact]
    public async Task EmailDispatcher_WithZeroFailureRate_ShouldSucceed()
    {
        var options = Options.Create(new ChannelOptions
        {
            Email = new ChannelConfig { SimulatedFailureRate = 0.0, SimulatedDelayMs = 10 }
        });
        var logger = new Mock<ILogger<EmailDispatcher>>().Object;
        var dispatcher = new EmailDispatcher(logger, options);

        var notification = new Notification(
            "ext-email", NotificationChannel.Email, "user@example.com",
            "body", 3, "Subject", _clock);

        var result = await dispatcher.DispatchAsync(notification, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Channel.Should().Be(NotificationChannel.Email);
    }

    [Fact]
    public async Task SmsDispatcher_WithFullFailureRate_ShouldFail()
    {
        var options = Options.Create(new ChannelOptions
        {
            Sms = new ChannelConfig { SimulatedFailureRate = 1.0, SimulatedDelayMs = 10 }
        });
        var logger = new Mock<ILogger<SmsDispatcher>>().Object;
        var dispatcher = new SmsDispatcher(logger, options);

        var notification = new Notification(
            "ext-sms", NotificationChannel.Sms, "+123", "body", 3, null, _clock);

        var result = await dispatcher.DispatchAsync(notification, CancellationToken.None);

        result.IsSuccess.Should().BeFalse();
        result.Channel.Should().Be(NotificationChannel.Sms);
        result.ErrorMessage.Should().NotBeNull();
    }
}
