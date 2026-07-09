using Microsoft.Extensions.Logging;
using NotificationService.Application.DTOs;
using NotificationService.Domain.Entities;
using NotificationService.Domain.Enums;

namespace NotificationService.Infrastructure.Dispatchers;

public abstract class SimulatedDispatcher : Application.Abstractions.IChannelDispatcher
{
    protected readonly ILogger Logger;
    private readonly Random _random = new();
    private readonly double _failureRate;
    private readonly int _simulatedDelayMs;

    protected SimulatedDispatcher(ILogger logger, double failureRate, int simulatedDelayMs)
    {
        Logger = logger;
        _failureRate = Math.Clamp(failureRate, 0, 1);
        _simulatedDelayMs = Math.Max(simulatedDelayMs, 10);
    }

    public abstract NotificationChannel Channel { get; }

    public async Task<DispatchResult> DispatchAsync(Notification notification, CancellationToken cancellationToken)
    {
        await Task.Delay(_random.Next(_simulatedDelayMs / 2, _simulatedDelayMs * 2), cancellationToken);

        if (_random.NextDouble() < _failureRate)
        {
            var error = $"Simulated {Channel} provider failure";
            LogFailure(notification, error);
            return DispatchResult.Failure(Channel, _simulatedDelayMs, error);
        }

        LogSuccess(notification);
        return DispatchResult.Success(Channel, _simulatedDelayMs);
    }

    protected abstract void LogSuccess(Notification notification);

    protected abstract void LogFailure(Notification notification, string error);
}
