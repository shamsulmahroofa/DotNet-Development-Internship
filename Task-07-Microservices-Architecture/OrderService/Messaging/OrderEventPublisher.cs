
using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

namespace OrderService.Messaging;

public class OrderEventPublisher : IAsyncDisposable
{
    private readonly IConfiguration _configuration;
    private readonly SemaphoreSlim _lock = new(1, 1);

    private IConnection? _connection;
    private IChannel? _channel;

    private const string ExchangeName = "orders.exchange";
    private const string RoutingKey = "order.created";

    public OrderEventPublisher(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    private async Task EnsureConnectionAsync()
    {
        if (_connection?.IsOpen == true && _channel?.IsOpen == true)
            return;

        var settings = _configuration.GetSection("RabbitMQ");

        var factory = new ConnectionFactory
        {
            HostName = settings["Host"] ?? "localhost",
            Port = int.Parse(settings["Port"] ?? "5672"),
            UserName = settings["Username"] ?? "guest",
            Password = settings["Password"] ?? "guest",
            AutomaticRecoveryEnabled = true
        };

        if (_connection == null || !_connection.IsOpen)
        {
            if (_channel != null)
            {
                await _channel.DisposeAsync();
                _channel = null;
            }

            if (_connection != null)
                await _connection.DisposeAsync();

            _connection = await factory.CreateConnectionAsync(
                "OrderService-Publisher");
        }

        if (_channel == null || !_channel.IsOpen)
        {
            _channel = await _connection.CreateChannelAsync();

            await _channel.ExchangeDeclareAsync(
                exchange: ExchangeName,
                type: ExchangeType.Direct,
                durable: true,
                autoDelete: false);
        }
    }

    public async Task PublishOrderCreatedAsync(
        OrderCreatedEvent orderEvent)
    {
        await _lock.WaitAsync();

        try
        {
            await EnsureConnectionAsync();

            var json = JsonSerializer.Serialize(orderEvent);
            var body = Encoding.UTF8.GetBytes(json);

            var properties = new BasicProperties
            {
                ContentType = "application/json",
                DeliveryMode = DeliveryModes.Persistent
            };

            await _channel!.BasicPublishAsync(
                exchange: ExchangeName,
                routingKey: RoutingKey,
                mandatory: true,
                basicProperties: properties,
                body: body);
        }
        finally
        {
            _lock.Release();
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_channel != null)
            await _channel.DisposeAsync();

        if (_connection != null)
            await _connection.DisposeAsync();

        _lock.Dispose();
    }
}
