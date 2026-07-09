namespace NotificationService.Infrastructure.Options;

public class RabbitMqOptions
{
    public const string SectionName = "RabbitMq";

    public string HostName { get; set; } = "localhost";
    public int Port { get; set; } = 5672;
    public string UserName { get; set; } = "guest";
    public string Password { get; set; } = "guest";
    public string VirtualHost { get; set; } = "/";
    public string ExchangeName { get; set; } = "notifications.exchange";
    public string QueueName { get; set; } = "notifications.queue";
    public string DeadLetterExchangeName { get; set; } = "notifications.dlx";
    public string DeadLetterQueueName { get; set; } = "notifications.dlq";
    public int PrefetchCount { get; set; } = 10;
}
