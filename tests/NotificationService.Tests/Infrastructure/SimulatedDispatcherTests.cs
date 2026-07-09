using FluentAssertions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using NotificationService.Domain.Entities;
using NotificationService.Domain.Enums;
using NotificationService.Infrastructure.Dispatchers;
using Clock = NotificationService.Domain.Abstractions.IClock;

namespace NotificationService.Tests.Infrastructure;

public class SimulatedDispatcherTests
{
    private readonly ILogger _logger = NullLogger.Instance;
    private readonly Clock _clock = TestClock.Create();

    private static TestDispatcher CreateDispatcher(double failureRate = 0.0, int delayMs = 10)
    {
        return new TestDispatcher(NullLogger.Instance, failureRate, delayMs);
    }

    [Fact]
    public async Task DispatchAsync_WithZeroFailureRate_ShouldSucceed()
    {
        var dispatcher = CreateDispatcher(failureRate: 0.0);
        var notification = CreateNotification();

        var result = await dispatcher.DispatchAsync(notification, CancellationToken.None);

        result.IsSuccess.Should().BeTrue();
        result.Channel.Should().Be(NotificationChannel.Email);
    }

    [Theory]
    [InlineData(NotificationChannel.Email)]
    [InlineData(NotificationChannel.Sms)]
    [InlineData(NotificationChannel.Push)]
    public void ChannelProperty_ShouldReturnCorrectChannel(NotificationChannel expected)
    {
        var dispatcher = new TestChannelDispatcher(NullLogger.Instance, expected);

        dispatcher.Channel.Should().Be(expected);
    }

    private Notification CreateNotification() =>
        new("ext-test", NotificationChannel.Email, "user@example.com",
            "body", 3, null, _clock);

    public class TestDispatcher : SimulatedDispatcher
    {
        public TestDispatcher(ILogger logger, double failureRate, int delayMs)
            : base(logger, failureRate, delayMs) { }

        public override NotificationChannel Channel => NotificationChannel.Email;

        protected override void LogSuccess(Notification notification) { }
        protected override void LogFailure(Notification notification, string error) { }
    }

    public class TestChannelDispatcher : SimulatedDispatcher
    {
        private readonly NotificationChannel _channel;

        public TestChannelDispatcher(ILogger logger, NotificationChannel channel)
            : base(logger, 0.0, 10) => _channel = channel;

        public override NotificationChannel Channel => _channel;

        protected override void LogSuccess(Notification notification) { }
        protected override void LogFailure(Notification notification, string error) { }
    }
}
