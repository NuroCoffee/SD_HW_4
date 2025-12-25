using RabbitMQ.Client;
internal class OutboxPublisher : BackgroundService
{
    private readonly IServiceProvider _provider;
    public OutboxPublisher(IServiceProvider provider) => _provider = provider;
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await Task.Delay(TimeSpan.FromSeconds(20), stoppingToken);
        while (!stoppingToken.IsCancellationRequested)
        {
            using var scope = _provider.CreateScope();
            var orderRepository = scope.ServiceProvider.GetRequiredService<IOrderRepository>();
            var unpublished = orderRepository.GetUnpublishedOutbox();
            foreach (var msg in unpublished)
            {
                var cmd = new OrderPaymentCommand(msg.MsgId, msg.UserId, msg.OrderId, msg.Amount);
                await RabbitMqHolder.Channel.BasicPublishAsync(exchange: "", routingKey: "pay-order", body: System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(cmd));
                orderRepository.MarkOutboxPublished(msg.Id);
                orderRepository.SaveChanges();
            }
            await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
        }
    }
}