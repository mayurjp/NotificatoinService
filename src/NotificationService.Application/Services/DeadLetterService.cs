using Microsoft.Extensions.Logging;
using NotificationService.Application.Abstractions;
using NotificationService.Domain.Abstractions;
using NotificationService.Domain.Entities;

namespace NotificationService.Application.Services;

public class DeadLetterService : IDeadLetterService
{
    private readonly IDeadLetterRepository _deadLetterRepository;
    private readonly IClock _clock;
    private readonly ILogger<DeadLetterService> _logger;

    public DeadLetterService(
        IDeadLetterRepository deadLetterRepository,
        IClock clock,
        ILogger<DeadLetterService> logger)
    {
        _deadLetterRepository = deadLetterRepository;
        _clock = clock;
        _logger = logger;
    }

    public async Task MoveToDeadLetterAsync(
        Notification notification,
        string finalError,
        CancellationToken cancellationToken)
    {
        var deadLetter = new DeadLetter(notification, finalError, _clock);

        notification.MarkFailed(_clock);

        await _deadLetterRepository.AddAsync(deadLetter, cancellationToken);
        await _deadLetterRepository.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Notification {NotificationId} moved to dead-letter queue. Channel: {Channel}, Attempts: {Attempts}, Error: {Error}",
            notification.Id,
            notification.Channel,
            notification.RetryCount,
            finalError);
    }
}
