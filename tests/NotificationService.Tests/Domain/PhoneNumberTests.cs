using FluentAssertions;
using NotificationService.Domain.ValueObjects;
using NotificationService.Domain.Exceptions;

namespace NotificationService.Tests.Domain;

public class PhoneNumberTests
{
    [Theory]
    [InlineData("+1234567890")]
    [InlineData("1234567890")]
    [InlineData("+1-234-567-890")]
    [InlineData("(123) 456-7890")]
    public void Create_WithValidPhone_ShouldSanitizeAndSucceed(string phone)
    {
        var number = new PhoneNumber(phone);

        number.Value.Should().NotContain("-");
        number.Value.Should().NotContain("(");
        number.Value.Should().NotContain(")");
        number.Value.Should().NotContain(" ");
        number.Value.Should().NotContain("+");
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("123")]
    public void Create_WithInvalidPhone_ShouldThrow(string phone)
    {
        Action act = () => new PhoneNumber(phone);

        act.Should().Throw<NotificationDomainException>();
    }
}
