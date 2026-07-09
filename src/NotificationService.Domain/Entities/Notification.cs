using NotificationService.Domain.Abstractions;
using NotificationService.Domain.Enums;
using NotificationService.Domain.Exceptions;

namespace NotificationService.Domain.Entities;

public class Notification
{
    public Guid Id { get; private set; }
    public string ExternalId { get; private set; }
    public NotificationChannel Channel { get; private set; }
    public string Recipient { get; private set; }
    public string? Subject { get; private set; }
    public string Body { get; private set; }
    public NotificationStatus Status { get; private set; }
    public int RetryCount { get; private set; }
    public int MaxRetries { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime UpdatedAtUtc { get; private set; }

    public ICollection<NotificationAttempt> Attempts { get; private set; } = new List<NotificationAttempt>();

    private Notification()
    {
    }

    public Notification(
        string externalId,
        NotificationChannel channel,
        string recipient,
        string body,
        int maxRetries,
        string? subject,
        IClock clock) : this()
    {
        if (string.IsNullOrWhiteSpace(externalId))
            throw new NotificationDomainException("ExternalId cannot be empty");
        if (string.IsNullOrWhiteSpace(recipient))
            throw new NotificationDomainException("Recipient cannot be empty");
        if (string.IsNullOrWhiteSpace(body))
            throw new NotificationDomainException("Body cannot be empty");
        if (maxRetries < 0)
            throw new NotificationDomainException("MaxRetries cannot be negative");

        Id = Guid.NewGuid();
        ExternalId = externalId;
        Channel = channel;
        Recipient = recipient;
        Body = body;
        Subject = subject;
        MaxRetries = maxRetries;
        Status = NotificationStatus.Pending;
        CreatedAtUtc = clock.UtcNow;
        UpdatedAtUtc = clock.UtcNow;
    }

    public void MarkProcessing(IClock clock)
    {
        Status = NotificationStatus.Processing;
        UpdatedAtUtc = clock.UtcNow;
    }

    public void MarkDelivered(IClock clock)
    {
        Status = NotificationStatus.Delivered;
        UpdatedAtUtc = clock.UtcNow;
    }

    public void MarkFailed(IClock clock)
    {
        Status = NotificationStatus.Failed;
        UpdatedAtUtc = clock.UtcNow;
    }

    public void IncrementRetry(IClock clock)
    {
        RetryCount++;
        UpdatedAtUtc = clock.UtcNow;
    }

    public bool CanRetry() => RetryCount < MaxRetries;

    public void AddAttempt(NotificationAttempt attempt)
    {
        Attempts.Add(attempt);
    }
}
