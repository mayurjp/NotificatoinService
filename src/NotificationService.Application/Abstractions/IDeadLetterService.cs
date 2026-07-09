using NotificationService.Domain.Entities;

namespace NotificationService.Application.Abstractions;

public interface IDeadLetterService
{
    Task MoveToDeadLetterAsync(Notification notification, string finalError, CancellationToken cancellationToken);
}
