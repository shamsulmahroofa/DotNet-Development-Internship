
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;
using NotificationService.Messaging;

namespace NotificationService;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly IConfiguration _configuration;

    private const string ExchangeName = "orders.exchange";
    private const string QueueName = "orders.notification.queue";
    private const string RoutingKey = "order.created";

    public Worker(
        ILogger<Worker> logger,
        IConfiguration configuration)
    {
        _logger = logger;
        _configuration = configuration;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        var settings = _configuration.GetSection("RabbitMQ");

        var factory = new ConnectionFactory
        {
            HostName = settings["Host"] ?? "localhost",
            Port = int.Parse(settings["Port"] ?? "5672"),
            UserName = settings["Username"] ?? "guest",
            Password = settings["Password"] ?? "guest",
            AutomaticRecoveryEnabled = true
        };

        IConnection? connection = null;
        IChannel? channel = null;

        try
        {
            connection = await factory.CreateConnectionAsync(
                "NotificationService-Consumer",
                stoppingToken);

            channel = await connection.CreateChannelAsync(
                cancellationToken: stoppingToken);

            await channel.ExchangeDeclareAsync(
                exchange: ExchangeName,
                type: ExchangeType.Direct,
                durable: true,
                autoDelete: false,
                cancellationToken: stoppingToken);

            await channel.QueueDeclareAsync(
                queue: QueueName,
                durable: true,
                exclusive: false,
                autoDelete: false,
                cancellationToken: stoppingToken);

            await channel.QueueBindAsync(
                queue: QueueName,
                exchange: ExchangeName,
                routingKey: RoutingKey,
                cancellationToken: stoppingToken);

            await channel.BasicQosAsync(
                prefetchSize: 0,
                prefetchCount: 1,
                global: false,
                cancellationToken: stoppingToken);

            var consumer = new AsyncEventingBasicConsumer(channel);

            consumer.ReceivedAsync += async (_, eventArgs) =>
            {
                try
                {
                    var json = Encoding.UTF8.GetString(
                        eventArgs.Body.Span);

                    var orderEvent =
                        JsonSerializer.Deserialize<OrderCreatedEvent>(json);

                    if (orderEvent == null)
                    {
                        throw new JsonException(
                            "Unable to deserialize order event.");
                    }

                    _logger.LogInformation(
                        "========== NEW ORDER NOTIFICATION ==========");

                    _logger.LogInformation(
                        "Order ID: {OrderId}", orderEvent.OrderId);

                    _logger.LogInformation(
                        "Customer: {CustomerName}",
                        orderEvent.CustomerName);

                    _logger.LogInformation(
                        "Email: {Email}", orderEvent.CustomerEmail);

                    _logger.LogInformation(
                        "Product ID: {ProductId}", orderEvent.ProductId);

                    _logger.LogInformation(
                        "Quantity: {Quantity}", orderEvent.Quantity);

                    _logger.LogInformation(
                        "Total Amount: {TotalAmount}",
                        orderEvent.TotalAmount);

                    _logger.LogInformation(
                        "Order Created: {CreatedAt}",
                        orderEvent.CreatedAt);

                    _logger.LogInformation(
                        "============================================");

                    await channel.BasicAckAsync(
                        deliveryTag: eventArgs.DeliveryTag,
                        multiple: false,
                        cancellationToken: stoppingToken);
                }
                catch (JsonException ex)
                {
                    _logger.LogError(
                        ex, "Invalid order event received.");

                    await channel.BasicRejectAsync(
                        deliveryTag: eventArgs.DeliveryTag,
                        requeue: false,
                        cancellationToken: stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        ex, "Error processing order notification.");

                    await channel.BasicNackAsync(
                        deliveryTag: eventArgs.DeliveryTag,
                        multiple: false,
                        requeue: true,
                        cancellationToken: stoppingToken);
                }
            };

            await channel.BasicConsumeAsync(
                queue: QueueName,
                autoAck: false,
                consumer: consumer,
                cancellationToken: stoppingToken);

            _logger.LogInformation(
                "NotificationService connected to RabbitMQ.");

            _logger.LogInformation(
                "Listening for order.created events...");

            await Task.Delay(
                Timeout.Infinite,
                stoppingToken);
        }
        catch (OperationCanceledException)
            when (stoppingToken.IsCancellationRequested)
        {
            _logger.LogInformation(
                "NotificationService is stopping.");
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex, "NotificationService failed.");
            throw;
        }
        finally
        {
            if (channel != null)
                await channel.DisposeAsync();

            if (connection != null)
                await connection.DisposeAsync();
        }
    }
}
