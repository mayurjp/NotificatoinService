using Moq;
using NotificationService.Domain.Abstractions;

namespace NotificationService.Tests;

public static class TestClock
{
    private static readonly DateTime FixedUtc = new(2024, 1, 1, 12, 0, 0, DateTimeKind.Utc);

    public static IClock Create(DateTime? utcNow = null)
    {
        var mock = new Mock<IClock>();
        mock.Setup(c => c.UtcNow).Returns(utcNow ?? FixedUtc);
        return mock.Object;
    }
}
