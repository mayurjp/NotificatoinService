using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NotificationService.Domain.Entities;
using NotificationService.Domain.Enums;
using NotificationService.Infrastructure.Options;

namespace NotificationService.Infrastructure.Dispatchers;

public class SmsDispatcher : SimulatedDispatcher
{
    private readonly ChannelConfig _config;

    public SmsDispatcher(ILogger<SmsDispatcher> logger, IOptions<ChannelOptions> options)
        : base(logger, options.Value.Sms.SimulatedFailureRate, options.Value.Sms.SimulatedDelayMs)
    {
        _config = options.Value.Sms;
    }

    public override NotificationChannel Channel => NotificationChannel.Sms;

    protected override void LogSuccess(Notification notification)
    {
        Logger.LogInformation(
            "[SMS] Sent to {Recipient} | Body: {Body}",
            notification.Recipient,
            notification.Body);
    }

    protected override void LogFailure(Notification notification, string error)
    {
        Logger.LogWarning(
            "[SMS] FAILED for {Recipient} | Error: {Error}",
            notification.Recipient,
            error);
    }
}
