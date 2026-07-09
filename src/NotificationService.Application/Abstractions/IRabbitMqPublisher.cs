namespace NotificationService.Application.Abstractions;

public interface IRabbitMqPublisher
{
    Task PublishAsync(string exchange, string routingKey, byte[] body, CancellationToken cancellationToken);
}
