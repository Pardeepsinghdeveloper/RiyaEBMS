using RabbitMQ.Client;

public class RabbitMqPublisher : IRabbitMqPublisher, IDisposable
{
    private readonly IConnection _connection;
    private readonly IModel _channel;

    public RabbitMqPublisher(string hostName = "rabbitmq")
    {
        var factory = new ConnectionFactory() { HostName = hostName };
        _connection = factory.CreateConnection();
        _channel = _connection.CreateModel();
    }

    public void Publish(string exchange, string routingKey, byte[] body)
    {
        if (!string.IsNullOrEmpty(exchange))
        {
            // declare exchange to ensure it exists
            _channel.ExchangeDeclare(exchange: exchange, type: ExchangeType.Direct, durable: true, autoDelete: false);
        }
        _channel.BasicPublish(exchange: exchange, routingKey: routingKey, basicProperties: null, body: body);
    }

    public void Dispose()
    {
        try { _channel?.Close(); _connection?.Close(); } catch { }
    }
}
