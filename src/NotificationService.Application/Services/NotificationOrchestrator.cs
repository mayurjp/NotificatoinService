using System.Diagnostics;
using Microsoft.Extensions.Logging;
using NotificationService.Application.Abstractions;
using NotificationService.Application.DTOs;
using NotificationService.Application.Mapping;
using NotificationService.Application.Validators;
using NotificationService.Domain.Abstractions;
using NotificationService.Domain.Entities;
using NotificationService.Domain.Enums;

namespace NotificationService.Application.Services;

public class NotificationOrchestrator
{
    private readonly INotificationRepository _notificationRepository;
    private readonly IEnumerable<IChannelDispatcher> _dispatchers;
    private readonly IRetryPolicyService _retryPolicyService;
    private readonly IDeadLetterService _deadLetterService;
    private readonly IClock _clock;
    private readonly ILogger<NotificationOrchestrator> _logger;

    public NotificationOrchestrator(
        INotificationRepository notificationRepository,
        IEnumerable<IChannelDispatcher> dispatchers,
        IRetryPolicyService retryPolicyService,
        IDeadLetterService deadLetterService,
        IClock clock,
        ILogger<NotificationOrchestrator> logger)
    {
        _notificationRepository = notificationRepository;
        _dispatchers = dispatchers;
        _retryPolicyService = retryPolicyService;
        _deadLetterService = deadLetterService;
        _clock = clock;
        _logger = logger;
    }

    public async Task ProcessAsync(
        NotificationMessage message,
        CancellationToken cancellationToken)
    {
        using var scope = _logger.BeginScope(new Dictionary<string, object>
        {
            ["ExternalId"] = message.ExternalId,
            ["Channel"] = message.Channel
        });

        _logger.LogInformation("Processing notification {ExternalId}", message.ExternalId);

        try
        {
            NotificationValidator.Validate(message);
            var channel = NotificationMapper.MapChannel(message.Channel);

            var existing = await _notificationRepository.GetByExternalIdAsync(
                message.ExternalId, cancellationToken);

            if (existing is { Status: NotificationStatus.Delivered })
            {
                _logger.LogInformation(
                    "Notification {ExternalId} already delivered. Skipping.", message.ExternalId);
                return;
            }

            if (existing is { Status: NotificationStatus.Processing })
            {
                return;
            }

            if (existing is not null)
            {
                await RetryExistingNotificationAsync(existing, cancellationToken);
                return;
            }

            await ProcessNewNotificationAsync(message, channel, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to process notification {ExternalId}", message.ExternalId);
            throw;
        }
    }

    private async Task ProcessNewNotificationAsync(
        NotificationMessage message,
        NotificationChannel channel,
        CancellationToken cancellationToken)
    {
        var notification = new Notification(
            message.ExternalId,
            channel,
            message.Recipient,
            message.Body,
            maxRetries: 3,
            message.Subject,
            _clock);

        await _notificationRepository.AddAsync(notification, cancellationToken);
        await _notificationRepository.SaveChangesAsync(cancellationToken);

        notification.MarkProcessing(_clock);
        await _notificationRepository.UpdateAsync(notification, cancellationToken);
        await _notificationRepository.SaveChangesAsync(cancellationToken);

        await DispatchWithRetryAsync(notification, cancellationToken);
    }

    private async Task RetryExistingNotificationAsync(
        Notification notification,
        CancellationToken cancellationToken)
    {
        notification.MarkProcessing(_clock);
        await _notificationRepository.UpdateAsync(notification, cancellationToken);
        await _notificationRepository.SaveChangesAsync(cancellationToken);

        await DispatchWithRetryAsync(notification, cancellationToken);
    }

    private async Task DispatchWithRetryAsync(
        Notification notification,
        CancellationToken cancellationToken)
    {
        while (true)
        {
            var dispatchResult = await AttemptDispatchAsync(notification, cancellationToken);

            if (dispatchResult.IsSuccess)
            {
                notification.MarkDelivered(_clock);
                await _notificationRepository.UpdateAsync(notification, cancellationToken);
                await _notificationRepository.SaveChangesAsync(cancellationToken);

                _logger.LogInformation(
                    "Notification {NotificationId} delivered successfully via {Channel}",
                    notification.Id,
                    notification.Channel);
                return;
            }

            notification.IncrementRetry(_clock);
            await _notificationRepository.UpdateAsync(notification, cancellationToken);
            await _notificationRepository.SaveChangesAsync(cancellationToken);

            if (!_retryPolicyService.ShouldRetry(notification.RetryCount, notification.MaxRetries))
            {
                await _deadLetterService.MoveToDeadLetterAsync(
                    notification,
                    dispatchResult.ErrorMessage ?? "Max retries exhausted",
                    cancellationToken);
                return;
            }

            var delay = _retryPolicyService.CalculateBackoffDelay(notification.RetryCount);
            _logger.LogWarning(
                "Notification {NotificationId} dispatch failed (attempt {Attempt}/{Max}). Retrying in {DelayMs}ms. Error: {Error}",
                notification.Id,
                notification.RetryCount,
                notification.MaxRetries,
                delay.TotalMilliseconds,
                dispatchResult.ErrorMessage);

            await Task.Delay(delay, cancellationToken);
        }
    }

    private async Task<DispatchResult> AttemptDispatchAsync(
        Notification notification,
        CancellationToken cancellationToken)
    {
        var dispatcher = _dispatchers.FirstOrDefault(d => d.Channel == notification.Channel);

        if (dispatcher is null)
        {
            _logger.LogError("No dispatcher found for channel {Channel}", notification.Channel);
            return DispatchResult.Failure(notification.Channel, 0, $"No dispatcher for channel: {notification.Channel}");
        }

        var sw = Stopwatch.StartNew();
        var result = await dispatcher.DispatchAsync(notification, cancellationToken);
        sw.Stop();

        var attempt = new NotificationAttempt(
            notification.Id,
            notification.RetryCount + 1,
            result.Result,
            sw.ElapsedMilliseconds,
            result.ErrorMessage,
            _clock);

        notification.AddAttempt(attempt);
        await _notificationRepository.UpdateAsync(notification, cancellationToken);
        await _notificationRepository.SaveChangesAsync(cancellationToken);

        return result;
    }
}
