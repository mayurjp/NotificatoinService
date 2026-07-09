using NotificationService.Domain.Enums;

namespace NotificationService.Application.DTOs;

public class DispatchResult
{
    public bool IsSuccess { get; }
    public DeliveryResult Result { get; }
    public string? ErrorMessage { get; }
    public long DurationMs { get; }
    public NotificationChannel Channel { get; }

    public DispatchResult(
        DeliveryResult result,
        NotificationChannel channel,
        long durationMs,
        string? errorMessage = null)
    {
        Result = result;
        Channel = channel;
        DurationMs = durationMs;
        ErrorMessage = errorMessage;
        IsSuccess = result == DeliveryResult.Success;
    }

    public static DispatchResult Success(NotificationChannel channel, long durationMs) =>
        new(DeliveryResult.Success, channel, durationMs);

    public static DispatchResult Failure(NotificationChannel channel, long durationMs, string errorMessage) =>
        new(DeliveryResult.Failure, channel, durationMs, errorMessage);
}
