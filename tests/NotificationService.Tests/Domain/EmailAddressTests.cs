using FluentAssertions;
using NotificationService.Domain.ValueObjects;
using NotificationService.Domain.Exceptions;

namespace NotificationService.Tests.Domain;

public class EmailAddressTests
{
    [Theory]
    [InlineData("test@example.com")]
    [InlineData("user@domain.co.uk")]
    [InlineData("a@b.c")]
    public void Create_WithValidEmail_ShouldSucceed(string email)
    {
        var address = new EmailAddress(email);

        address.Value.Should().Be(email.ToLowerInvariant());
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("notanemail")]
    public void Create_WithInvalidEmail_ShouldThrow(string email)
    {
        Action act = () => new EmailAddress(email);

        act.Should().Throw<NotificationDomainException>();
    }
}
