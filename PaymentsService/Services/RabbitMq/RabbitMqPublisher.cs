using RabbitMQ.Client;

internal class RabbitMqPublisher
{
    public async Task PublishAsync(string queue, object msg)
    {
        var body = System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(msg);
        await RabbitMqHolder.Channel.BasicPublishAsync(exchange: "", routingKey: queue, body: body);
    }
}