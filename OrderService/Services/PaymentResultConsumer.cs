using RabbitMQ.Client;
using RabbitMQ.Client.Events;

internal class PaymentResultConsumer : BackgroundService
{
    private readonly IServiceProvider _provider;
    public PaymentResultConsumer(IServiceProvider provider) => _provider = provider;
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await Task.Delay(TimeSpan.FromSeconds(15), stoppingToken);
        var consumer = new AsyncEventingBasicConsumer(RabbitMqHolder.Channel);
        consumer.ReceivedAsync += async (model, e) =>
        {
            using var scope = _provider.CreateScope();
            var orderRepository = scope.ServiceProvider.GetRequiredService<IOrderRepository>();
            try
            {
                var body = e.Body.ToArray();
                var result = System.Text.Json.JsonSerializer.Deserialize<OrderPaymentResult>(body);
                var newStatus = result.Successed ? Status.FINISHED : Status.CANCELLED;
                orderRepository.UpdateOrderStatus(result.OrderId, newStatus);
                orderRepository.SaveChanges();
                await RabbitMqHolder.Channel.BasicAckAsync(e.DeliveryTag, false);
            }
            catch { await RabbitMqHolder.Channel.BasicNackAsync(e.DeliveryTag, false, true); }
        };
        await RabbitMqHolder.Channel.BasicConsumeAsync("order-payment-result", false, consumer, stoppingToken);
    }
}