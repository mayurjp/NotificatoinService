using NotificationService.Application.DTOs;
using NotificationService.Domain.Entities;
using NotificationService.Domain.Enums;

namespace NotificationService.Application.Abstractions;

public interface IChannelDispatcher
{
    NotificationChannel Channel { get; }
    Task<DispatchResult> DispatchAsync(Notification notification, CancellationToken cancellationToken);
}
