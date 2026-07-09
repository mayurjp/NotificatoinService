using NotificationService.Domain.Entities;

namespace NotificationService.Application.Abstractions;

public interface IDeadLetterRepository
{
    Task AddAsync(DeadLetter deadLetter, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
