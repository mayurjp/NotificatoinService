using Microsoft.Extensions.Options;
using NotificationService.Application.Abstractions;

namespace NotificationService.Application.Services;

public class RetryPolicyService : IRetryPolicyService
{
    private readonly RetryPolicyOptions _options;

    public RetryPolicyService(IOptions<RetryPolicyOptions> options)
    {
        _options = options?.Value ?? throw new ArgumentNullException(nameof(options));
    }

    public bool ShouldRetry(int currentRetryCount, int maxRetries)
    {
        return currentRetryCount < maxRetries;
    }

    public TimeSpan CalculateBackoffDelay(int retryCount)
    {
        var delay = _options.BaseDelaySeconds
                    * Math.Pow(_options.BackoffMultiplier, retryCount);

        return TimeSpan.FromSeconds(Math.Min(delay, _options.MaxDelaySeconds));
    }
}

public class RetryPolicyOptions
{
    public const string SectionName = "Retry";

    public int MaxAttempts { get; set; } = 3;
    public double BaseDelaySeconds { get; set; } = 1;
    public double BackoffMultiplier { get; set; } = 2;
    public double MaxDelaySeconds { get; set; } = 60;
}
