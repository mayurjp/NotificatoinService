using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NotificationService.Domain.Entities;
using NotificationService.Domain.Enums;
using NotificationService.Infrastructure.Options;

namespace NotificationService.Infrastructure.Dispatchers;

public class EmailDispatcher : SimulatedDispatcher
{
    private readonly ChannelConfig _config;

    public EmailDispatcher(ILogger<EmailDispatcher> logger, IOptions<ChannelOptions> options)
        : base(logger, options.Value.Email.SimulatedFailureRate, options.Value.Email.SimulatedDelayMs)
    {
        _config = options.Value.Email;
    }

    public override NotificationChannel Channel => NotificationChannel.Email;

    protected override void LogSuccess(Notification notification)
    {
        Logger.LogInformation(
            "[EMAIL] Sent to {Recipient} | Subject: {Subject} | Body: {Body}",
            notification.Recipient,
            notification.Subject ?? "(none)",
            notification.Body);
    }

    protected override void LogFailure(Notification notification, string error)
    {
        Logger.LogWarning(
            "[EMAIL] FAILED for {Recipient} | Subject: {Subject} | Error: {Error}",
            notification.Recipient,
            notification.Subject ?? "(none)",
            error);
    }
}
