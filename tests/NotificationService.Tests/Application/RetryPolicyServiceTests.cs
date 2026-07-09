using FluentAssertions;
using Microsoft.Extensions.Options;
using Moq;
using NotificationService.Application.Services;

namespace NotificationService.Tests.Application;

public class RetryPolicyServiceTests
{
    private static RetryPolicyService CreateService(
        double baseDelay = 1, double multiplier = 2, int maxAttempts = 3, double maxDelay = 60)
    {
        var options = Options.Create(new RetryPolicyOptions
        {
            BaseDelaySeconds = baseDelay,
            BackoffMultiplier = multiplier,
            MaxAttempts = maxAttempts,
            MaxDelaySeconds = maxDelay
        });

        return new RetryPolicyService(options);
    }

    [Theory]
    [InlineData(0, 3, true)]
    [InlineData(1, 3, true)]
    [InlineData(2, 3, true)]
    [InlineData(3, 3, false)]
    [InlineData(5, 3, false)]
    public void ShouldRetry_ShouldReturnExpectedResult(int currentRetries, int maxRetries, bool expected)
    {
        var service = CreateService();

        service.ShouldRetry(currentRetries, maxRetries).Should().Be(expected);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 2)]
    [InlineData(2, 4)]
    [InlineData(3, 8)]
    public void CalculateBackoffDelay_ShouldUseExponentialFormula(int retryCount, double expectedSeconds)
    {
        var service = CreateService(baseDelay: 1, multiplier: 2);

        var delay = service.CalculateBackoffDelay(retryCount);

        delay.TotalSeconds.Should().BeApproximately(expectedSeconds, 0.01);
    }

    [Fact]
    public void CalculateBackoffDelay_ShouldNotExceedMaxDelay()
    {
        var service = CreateService(baseDelay: 10, multiplier: 2, maxDelay: 15);

        var delay = service.CalculateBackoffDelay(3);

        delay.TotalSeconds.Should().Be(15);
    }
}
