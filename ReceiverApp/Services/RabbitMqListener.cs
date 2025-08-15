using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;

public class RabbitMqListener : BackgroundService
{
    private IConnection? _connection;
    private IChannel? _channel;
    private const string QueueName = "message_queue";

    public RabbitMqListener()
    {
        // The constructor should be simple. 
        // We will create the connection when the service actually starts.
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        Console.WriteLine("--> RabbitMQ listener is starting...");

        try
        {
            // Use the service name 'rabbitmq' as the hostname inside Docker
            var factory = new ConnectionFactory() { HostName = "rabbitmq" };

            // Create the connection and channel when the service starts
            _connection = await factory.CreateConnectionAsync(stoppingToken);
            _channel = await _connection.CreateChannelAsync();

            await _channel.QueueDeclareAsync(
                queue: QueueName,
                durable: false,
                exclusive: false,
                autoDelete: false,
                arguments: null);

            var consumer = new AsyncEventingBasicConsumer(_channel);

            consumer.ReceivedAsync += async (sender, ea) =>
            {
                var body = ea.Body.ToArray();
                var message = Encoding.UTF8.GetString(body);
                Console.WriteLine($"--> [RabbitMQ] Received message: '{message}'");
                await _channel.BasicAckAsync(ea.DeliveryTag, multiple: false);
            };

            await _channel.BasicConsumeAsync(
                queue: QueueName,
                autoAck: false,
                consumer: consumer);

            Console.WriteLine("--> RabbitMQ listener is running.");

            // Keep the service running until it's told to stop
            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
        catch (OperationCanceledException)
        {
            // This is expected when the service is stopping, so we don't need to log an error.
            Console.WriteLine("--> RabbitMQ listener is stopping due to cancellation.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"--> RabbitMQ listener failed to start: {ex.Message}");
        }
    }

    public override async Task StopAsync(CancellationToken stoppingToken)
    {
        Console.WriteLine("--> RabbitMQ listener is stopping...");

        if (_channel is not null)
        {
            await _channel.CloseAsync();
        }

        if (_connection is not null)
        {
            await _connection.CloseAsync();
        }

        await base.StopAsync(stoppingToken);
    }
}