using RabbitMQ.Client;
using System.Text;

public class RabbitMqSender : IMessageSender
{
    private IConnection? _connection;
    private IChannel? _channel;
    private const string QueueName = "message_queue";
    private bool _isInitialized = false;

    public string Type => "RABBITMQ";

    public RabbitMqSender()
    {
        // Don't use async void - initialize when needed
    }

    private async Task InitializeAsync()
    {
        if (_isInitialized) return;

        var factory = new ConnectionFactory() { HostName = "rabbitmq" };
        _connection = await factory.CreateConnectionAsync();
        _channel = await _connection.CreateChannelAsync();

        // Use QueueDeclareAsync instead of QueueBindAsync
        await _channel.QueueDeclareAsync(
            queue: QueueName,
            durable: false,
            exclusive: false,
            autoDelete: false,
            arguments: null);

        _isInitialized = true;
    }

    public async Task<string> SendMessageAsync(string message)
    {
        await InitializeAsync();

        var body = Encoding.UTF8.GetBytes(message);

        // Use BasicPublishAsync without generic type parameter
        await _channel!.BasicPublishAsync(
            exchange: string.Empty,
            routingKey: QueueName,
            body: body);

        return "Message sent via RABBITMQ";
    }

    public async ValueTask DisposeAsync()
    {
        if (_channel != null)
        {
            await _channel.CloseAsync();
            _channel.Dispose();
        }

        if (_connection != null)
        {
            await _connection.CloseAsync();
            _connection.Dispose();
        }
    }
}