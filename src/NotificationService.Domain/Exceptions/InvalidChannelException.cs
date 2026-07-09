namespace NotificationService.Domain.Exceptions;

public class InvalidChannelException : NotificationDomainException
{
    public InvalidChannelException(string channel)
        : base($"Invalid notification channel: {channel}")
    {
    }
}
