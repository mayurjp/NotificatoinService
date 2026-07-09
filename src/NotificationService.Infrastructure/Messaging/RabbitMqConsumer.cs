using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NotificationService.Application.Abstractions;
using NotificationService.Application.DTOs;
using NotificationService.Infrastructure.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace NotificationService.Infrastructure.Messaging;

public class RabbitMqConsumer : IRabbitMqPublisher, IAsyncDisposable
{
    private readonly RabbitMqOptions _options;
    private readonly ILogger<RabbitMqConsumer> _logger;
    private IConnection? _connection;
    private IChannel? _channel;
    private readonly SemaphoreSlim _initLock = new(1, 1);

    public RabbitMqConsumer(
        IOptions<RabbitMqOptions> options,
        ILogger<RabbitMqConsumer> logger)
    {
        _options = options.Value;
        _logger = logger;
    }

    private async Task<IChannel> GetOrCreateChannelAsync(CancellationToken cancellationToken)
    {
        if (_channel is { IsOpen: true })
            return _channel;

        await _initLock.WaitAsync(cancellationToken);
        try
        {
            if (_channel is { IsOpen: true })
                return _channel;

            var factory = new ConnectionFactory
            {
                HostName = _options.HostName,
                Port = _options.Port,
                UserName = _options.UserName,
                Password = _options.Password,
                VirtualHost = _options.VirtualHost,
                AutomaticRecoveryEnabled = true,
                NetworkRecoveryInterval = TimeSpan.FromSeconds(10)
            };

            _connection = await factory.CreateConnectionAsync(cancellationToken);
            _channel = await _connection.CreateChannelAsync(cancellationToken: cancellationToken);

            await DeclareTopologyAsync(_channel);

            _logger.LogInformation(
                "RabbitMQ connection established. Exchange: {Exchange}, Queue: {Queue}, DLX: {Dlx}",
                _options.ExchangeName,
                _options.QueueName,
                _options.DeadLetterExchangeName);
        }
        finally
        {
            _initLock.Release();
        }

        return _channel;
    }

    private async Task DeclareTopologyAsync(IChannel channel)
    {
        await channel.ExchangeDeclareAsync(_options.ExchangeName, ExchangeType.Direct, durable: true);
        await channel.QueueDeclareAsync(_options.QueueName, durable: true, exclusive: false, autoDelete: false);
        await channel.QueueBindAsync(_options.QueueName, _options.ExchangeName, "notification.#");

        await channel.ExchangeDeclareAsync(_options.DeadLetterExchangeName, ExchangeType.Direct, durable: true);
        await channel.QueueDeclareAsync(_options.DeadLetterQueueName, durable: true, exclusive: false, autoDelete: false);
        await channel.QueueBindAsync(_options.DeadLetterQueueName, _options.DeadLetterExchangeName, "deadletter.#");

        await channel.BasicQosAsync(0, (ushort)_options.PrefetchCount, false);
    }

    public async Task StartConsumingAsync(
        Func<NotificationMessage, Task> handler,
        CancellationToken cancellationToken)
    {
        var channel = await GetOrCreateChannelAsync(cancellationToken);

        var consumer = new AsyncEventingBasicConsumer(channel);

        consumer.ReceivedAsync += async (_, ea) =>
        {
            try
            {
                var body = ea.Body.ToArray();
                var json = Encoding.UTF8.GetString(body);
                var message = JsonSerializer.Deserialize<NotificationMessage>(json);

                if (message is null)
                {
                    _logger.LogWarning("Received invalid message. NACK.");
                    await channel.BasicNackAsync(ea.DeliveryTag, false, false);
                    return;
                }

                await handler(message);

                await channel.BasicAckAsync(ea.DeliveryTag, false);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing message. NACK with requeue.");
                await channel.BasicNackAsync(ea.DeliveryTag, false, true);
            }
        };

        await channel.BasicConsumeAsync(
            queue: _options.QueueName,
            autoAck: false,
            consumer: consumer,
            cancellationToken: cancellationToken);

        _logger.LogInformation("RabbitMQ consumer started on queue: {Queue}", _options.QueueName);
    }

    public async Task PublishAsync(string exchange, string routingKey, byte[] body, CancellationToken cancellationToken)
    {
        var channel = await GetOrCreateChannelAsync(cancellationToken);

        await channel.BasicPublishAsync(
            exchange: exchange,
            routingKey: routingKey,
            mandatory: false,
            body: body,
            cancellationToken);

        _logger.LogInformation(
            "Published message to exchange {Exchange} with routing key {RoutingKey}",
            exchange,
            routingKey);
    }

    public async ValueTask DisposeAsync()
    {
        if (_channel is not null)
            await _channel.DisposeAsync();
        if (_connection is not null)
            await _connection.DisposeAsync();
    }
}
