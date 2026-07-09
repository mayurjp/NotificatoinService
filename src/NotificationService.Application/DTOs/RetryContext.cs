using NotificationService.Domain.Entities;
using NotificationService.Domain.Enums;

namespace NotificationService.Application.DTOs;

public class RetryContext
{
    public Notification Notification { get; }
    public int CurrentRetryCount { get; }
    public int MaxRetries { get; }
    public string? LastError { get; }

    public RetryContext(Notification notification, string? lastError)
    {
        Notification = notification;
        CurrentRetryCount = notification.RetryCount;
        MaxRetries = notification.MaxRetries;
        LastError = lastError;
    }

    public bool ShouldRetry() => CurrentRetryCount < MaxRetries;

    public bool IsExhausted() => CurrentRetryCount >= MaxRetries;
}
