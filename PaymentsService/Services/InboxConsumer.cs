using RabbitMQ.Client;
using RabbitMQ.Client.Events;

internal class InboxConsumer : BackgroundService
{
    private readonly IServiceProvider _provider;
    public InboxConsumer(IServiceProvider provider) => _provider = provider;
    protected override async Task ExecuteAsync (CancellationToken stoppingToken)
    {
        await Task.Delay(TimeSpan.FromSeconds(15), stoppingToken);
        var consumer = new AsyncEventingBasicConsumer(RabbitMqHolder.Channel);
        consumer.ReceivedAsync += async (model, e) =>
        {
            using var scope = _provider.CreateScope();
            var processor = scope.ServiceProvider.GetRequiredService<PaymentProcessor>();
            try
            {
                var body = e.Body.ToArray();
                var msg = System.Text.Json.JsonSerializer.Deserialize<OrderPaymentCommand>(body);
                processor.ProcessPayment(msg);
                await RabbitMqHolder.Channel.BasicAckAsync(e.DeliveryTag, false);
            } catch { await RabbitMqHolder.Channel.BasicNackAsync(e.DeliveryTag, false, true); }
        };
        await RabbitMqHolder.Channel.BasicConsumeAsync("pay-order", false, consumer, stoppingToken);
    }
}