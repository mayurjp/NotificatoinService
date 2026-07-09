using NotificationService.Domain.Entities;

namespace NotificationService.Application.Abstractions;

public interface IRetryPolicyService
{
    bool ShouldRetry(int currentRetryCount, int maxRetries);
    TimeSpan CalculateBackoffDelay(int retryCount);
}
