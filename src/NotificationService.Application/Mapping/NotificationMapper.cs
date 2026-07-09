using NotificationService.Application.DTOs;
using NotificationService.Application.Validators;
using NotificationService.Domain.Enums;
using NotificationService.Domain.Exceptions;

namespace NotificationService.Application.Mapping;

public static class NotificationMapper
{
    public static NotificationChannel MapChannel(string channel)
    {
        return channel.ToLowerInvariant() switch
        {
            "email" => NotificationChannel.Email,
            "sms" => NotificationChannel.Sms,
            "push" => NotificationChannel.Push,
            _ => throw new InvalidChannelException(channel)
        };
    }

    public static string MapChannelToString(NotificationChannel channel)
    {
        return channel switch
        {
            NotificationChannel.Email => "email",
            NotificationChannel.Sms => "sms",
            NotificationChannel.Push => "push",
            _ => throw new InvalidChannelException(channel.ToString())
        };
    }
}
