public interface IRabbitMqPublisher
{
    void Publish(string exchange, string routingKey, byte[] body);
}
