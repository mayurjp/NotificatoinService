using NotificationService.Domain.Abstractions;
using NotificationService.Domain.Enums;
using NotificationService.Domain.Exceptions;

namespace NotificationService.Domain.Entities;

public class DeadLetter
{
    public Guid Id { get; private set; }
    public Guid NotificationId { get; private set; }
    public NotificationChannel OriginalChannel { get; private set; }
    public string OriginalRecipient { get; private set; }
    public string OriginalBody { get; private set; }
    public string? FinalError { get; private set; }
    public int TotalAttempts { get; private set; }
    public DateTime DeadLetteredAtUtc { get; private set; }

    private DeadLetter()
    {
    }

    public DeadLetter(
        Notification notification,
        string? finalError,
        IClock clock) : this()
    {
        if (notification == null)
            throw new NotificationDomainException("Notification cannot be null");

        Id = Guid.NewGuid();
        NotificationId = notification.Id;
        OriginalChannel = notification.Channel;
        OriginalRecipient = notification.Recipient;
        OriginalBody = notification.Body;
        FinalError = finalError;
        TotalAttempts = notification.RetryCount;
        DeadLetteredAtUtc = clock.UtcNow;
    }
}
