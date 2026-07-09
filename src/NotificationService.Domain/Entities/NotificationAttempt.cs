using NotificationService.Domain.Abstractions;
using NotificationService.Domain.Enums;
using NotificationService.Domain.Exceptions;

namespace NotificationService.Domain.Entities;

public class NotificationAttempt
{
    public Guid Id { get; private set; }
    public Guid NotificationId { get; private set; }
    public int AttemptNumber { get; private set; }
    public DeliveryResult Result { get; private set; }
    public string? ErrorMessage { get; private set; }
    public long DurationMs { get; private set; }
    public DateTime AttemptedAtUtc { get; private set; }

    private NotificationAttempt()
    {
    }

    public NotificationAttempt(
        Guid notificationId,
        int attemptNumber,
        DeliveryResult result,
        long durationMs,
        string? errorMessage,
        IClock clock) : this()
    {
        if (notificationId == Guid.Empty)
            throw new NotificationDomainException("NotificationId cannot be empty");
        if (attemptNumber < 1)
            throw new NotificationDomainException("AttemptNumber must be >= 1");

        Id = Guid.NewGuid();
        NotificationId = notificationId;
        AttemptNumber = attemptNumber;
        Result = result;
        DurationMs = durationMs;
        ErrorMessage = errorMessage;
        AttemptedAtUtc = clock.UtcNow;
    }
}
