using NotificationService.Application.DTOs;
using NotificationService.Domain.Exceptions;

namespace NotificationService.Application.Validators;

public static class NotificationValidator
{
    public static void Validate(NotificationMessage message)
    {
        if (string.IsNullOrWhiteSpace(message.ExternalId))
            throw new NotificationDomainException("ExternalId is required");

        if (string.IsNullOrWhiteSpace(message.Channel))
            throw new NotificationDomainException("Channel is required");

        if (string.IsNullOrWhiteSpace(message.Recipient))
            throw new NotificationDomainException("Recipient is required");

        if (string.IsNullOrWhiteSpace(message.Body))
            throw new NotificationDomainException("Body is required");

        var validChannels = new[] { "email", "sms", "push" };
        if (!validChannels.Contains(message.Channel.ToLowerInvariant()))
            throw new InvalidChannelException(message.Channel);
    }
}
