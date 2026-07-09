using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NotificationService.Domain.Entities;
using NotificationService.Domain.Enums;
using NotificationService.Infrastructure.Options;

namespace NotificationService.Infrastructure.Dispatchers;

public class PushNotificationDispatcher : SimulatedDispatcher
{
    private readonly ChannelConfig _config;

    public PushNotificationDispatcher(ILogger<PushNotificationDispatcher> logger, IOptions<ChannelOptions> options)
        : base(logger, options.Value.Push.SimulatedFailureRate, options.Value.Push.SimulatedDelayMs)
    {
        _config = options.Value.Push;
    }

    public override NotificationChannel Channel => NotificationChannel.Push;

    protected override void LogSuccess(Notification notification)
    {
        Logger.LogInformation(
            "[PUSH] Sent to {Recipient} | Title: {Subject} | Body: {Body}",
            notification.Recipient,
            notification.Subject ?? "(none)",
            notification.Body);
    }

    protected override void LogFailure(Notification notification, string error)
    {
        Logger.LogWarning(
            "[PUSH] FAILED for {Recipient} | Error: {Error}",
            notification.Recipient,
            error);
    }
}
