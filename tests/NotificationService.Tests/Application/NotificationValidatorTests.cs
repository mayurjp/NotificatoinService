using FluentAssertions;
using NotificationService.Application.DTOs;
using NotificationService.Application.Validators;
using NotificationService.Domain.Exceptions;

namespace NotificationService.Tests.Application;

public class NotificationValidatorTests
{
    [Fact]
    public void Validate_WithValidMessage_ShouldNotThrow()
    {
        var message = new NotificationMessage
        {
            ExternalId = "ext-123",
            Channel = "email",
            Recipient = "user@example.com",
            Body = "Hello World"
        };

        Action act = () => NotificationValidator.Validate(message);

        act.Should().NotThrow();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Validate_WithMissingExternalId_ShouldThrow(string? externalId)
    {
        var message = new NotificationMessage
        {
            ExternalId = externalId!,
            Channel = "email",
            Recipient = "user@example.com",
            Body = "hello"
        };

        Action act = () => NotificationValidator.Validate(message);

        act.Should().Throw<NotificationDomainException>();
    }

    [Fact]
    public void Validate_WithUnknownChannel_ShouldThrow()
    {
        var message = new NotificationMessage
        {
            ExternalId = "ext-123",
            Channel = "fax",
            Recipient = "123",
            Body = "hello"
        };

        Action act = () => NotificationValidator.Validate(message);

        act.Should().Throw<InvalidChannelException>();
    }
}
