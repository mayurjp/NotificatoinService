using FluentAssertions;
using Moq;
using NotificationService.Application.Abstractions;
using NotificationService.Application.DTOs;
using NotificationService.Application.Services;
using NotificationService.Domain.Abstractions;
using NotificationService.Domain.Entities;
using NotificationService.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace NotificationService.Tests.Application;

public class NotificationOrchestratorTests
{
    private readonly Mock<INotificationRepository> _notificationRepo = new();
    private readonly Mock<IRetryPolicyService> _retryPolicy = new();
    private readonly Mock<IChannelDispatcher> _dispatcher = new();
    private readonly Mock<IDeadLetterService> _deadLetterService = new();
    private readonly IClock _clock = TestClock.Create();
    private readonly Mock<ILogger<NotificationOrchestrator>> _logger = new();

    private NotificationOrchestrator CreateOrchestrator()
    {
        return new NotificationOrchestrator(
            _notificationRepo.Object,
            new[] { _dispatcher.Object },
            _retryPolicy.Object,
            _deadLetterService.Object,
            _clock,
            _logger.Object);
    }

    [Fact]
    public async Task ProcessAsync_WithValidMessage_ShouldDispatchAndMarkDelivered()
    {
        _notificationRepo.Setup(r => r.GetByExternalIdAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Notification?)null);

        _retryPolicy.Setup(r => r.ShouldRetry(It.IsAny<int>(), It.IsAny<int>()))
            .Returns(true);

        _dispatcher.Setup(d => d.Channel).Returns(NotificationChannel.Email);
        _dispatcher.Setup(d => d.DispatchAsync(It.IsAny<Notification>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(DispatchResult.Success(NotificationChannel.Email, 100));

        var orchestrator = CreateOrchestrator();

        var message = new NotificationMessage
        {
            ExternalId = "ext-success",
            Channel = "email",
            Recipient = "user@example.com",
            Body = "Hello"
        };

        await orchestrator.ProcessAsync(message, CancellationToken.None);

        _notificationRepo.Verify(r => r.AddAsync(
            It.IsAny<Notification>(), It.IsAny<CancellationToken>()), Times.Once);

        _deadLetterService.Verify(
            d => d.MoveToDeadLetterAsync(
                It.IsAny<Notification>(), It.IsAny<string>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task ProcessAsync_WhenAlreadyDelivered_ShouldSkip()
    {
        var deliveredNotification = CreateDeliveredNotification("ext-done");

        _notificationRepo.Setup(r => r.GetByExternalIdAsync("ext-done", It.IsAny<CancellationToken>()))
            .ReturnsAsync(deliveredNotification);

        var orchestrator = CreateOrchestrator();

        var message = new NotificationMessage
        {
            ExternalId = "ext-done",
            Channel = "email",
            Recipient = "user@example.com",
            Body = "Hello"
        };

        await orchestrator.ProcessAsync(message, CancellationToken.None);

        _dispatcher.Verify(
            d => d.DispatchAsync(It.IsAny<Notification>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task ProcessAsync_WhenDispatchFailsAndRetriesExhausted_ShouldDeadLetter()
    {
        _notificationRepo.Setup(r => r.GetByExternalIdAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Notification?)null);

        _retryPolicy.Setup(r => r.ShouldRetry(0, 3)).Returns(true);
        _retryPolicy.Setup(r => r.ShouldRetry(1, 3)).Returns(false);
        _retryPolicy.Setup(r => r.CalculateBackoffDelay(It.IsAny<int>()))
            .Returns(TimeSpan.FromMilliseconds(1));

        _dispatcher.Setup(d => d.Channel).Returns(NotificationChannel.Email);
        _dispatcher.Setup(d => d.DispatchAsync(It.IsAny<Notification>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(DispatchResult.Failure(NotificationChannel.Email, 100, "Provider error"));

        var orchestrator = CreateOrchestrator();

        var message = new NotificationMessage
        {
            ExternalId = "ext-fail",
            Channel = "email",
            Recipient = "user@example.com",
            Body = "Hello"
        };

        await orchestrator.ProcessAsync(message, CancellationToken.None);

        _deadLetterService.Verify(
            d => d.MoveToDeadLetterAsync(
                It.IsAny<Notification>(), "Provider error", It.IsAny<CancellationToken>()),
            Times.Once);
    }

    private Notification CreateDeliveredNotification(string externalId)
    {
        var notification = new Notification(
            externalId, NotificationChannel.Email, "user@example.com",
            "body", 3, null, _clock);
        notification.MarkDelivered(_clock);
        return notification;
    }
}
