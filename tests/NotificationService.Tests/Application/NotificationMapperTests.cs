using FluentAssertions;
using NotificationService.Application.Mapping;
using NotificationService.Domain.Enums;
using NotificationService.Domain.Exceptions;

namespace NotificationService.Tests.Application;

public class NotificationMapperTests
{
    [Theory]
    [InlineData("email", NotificationChannel.Email)]
    [InlineData("EMAIL", NotificationChannel.Email)]
    [InlineData("Email", NotificationChannel.Email)]
    [InlineData("sms", NotificationChannel.Sms)]
    [InlineData("push", NotificationChannel.Push)]
    public void MapChannel_ShouldMapCorrectly(string input, NotificationChannel expected)
    {
        NotificationMapper.MapChannel(input).Should().Be(expected);
    }

    [Fact]
    public void MapChannel_WithUnknownChannel_ShouldThrow()
    {
        Action act = () => NotificationMapper.MapChannel("unknown");

        act.Should().Throw<InvalidChannelException>();
    }

    [Theory]
    [InlineData(NotificationChannel.Email, "email")]
    [InlineData(NotificationChannel.Sms, "sms")]
    [InlineData(NotificationChannel.Push, "push")]
    public void MapChannelToString_ShouldMapCorrectly(NotificationChannel channel, string expected)
    {
        NotificationMapper.MapChannelToString(channel).Should().Be(expected);
    }
}
