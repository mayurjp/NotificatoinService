using NotificationService.Application.Services;
using NotificationService.Infrastructure.Messaging;

namespace NotificationService.Worker;

public class NotificationConsumerWorker : BackgroundService
{
    private readonly RabbitMqConsumer _consumer;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<NotificationConsumerWorker> _logger;
    private readonly IHostApplicationLifetime _lifetime;

    public NotificationConsumerWorker(
        RabbitMqConsumer consumer,
        IServiceScopeFactory scopeFactory,
        ILogger<NotificationConsumerWorker> logger,
        IHostApplicationLifetime lifetime)
    {
        _consumer = consumer;
        _scopeFactory = scopeFactory;
        _logger = logger;
        _lifetime = lifetime;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Notification Consumer Worker starting");

        try
        {
            await _consumer.StartConsumingAsync(
                async message =>
                {
                    await ProcessMessageAsync(message, stoppingToken);
                },
                stoppingToken);

            var tcs = new TaskCompletionSource();
            stoppingToken.Register(() => tcs.TrySetResult());
            await tcs.Task;

            _logger.LogInformation("Notification Consumer Worker stopping");
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogCritical(ex, "Fatal error in Notification Consumer Worker");
            _lifetime.StopApplication();
        }
    }

    private async Task ProcessMessageAsync(
        Application.DTOs.NotificationMessage message,
        CancellationToken cancellationToken)
    {
        using var scope = _scopeFactory.CreateAsyncScope();
        var orchestrator = scope.ServiceProvider.GetRequiredService<NotificationOrchestrator>();

        await orchestrator.ProcessAsync(message, cancellationToken);
    }
}
