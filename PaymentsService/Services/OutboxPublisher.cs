using RabbitMQ.Client;
internal class OutboxPublisher : BackgroundService
{
    private readonly IServiceProvider _provider;
    public OutboxPublisher(IServiceProvider provider) => _provider = provider;
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await Task.Delay(TimeSpan.FromSeconds(20), stoppingToken);
        var publisher = new RabbitMqPublisher();
        while (!stoppingToken.IsCancellationRequested)
        {
            using var scope = _provider.CreateScope();
            var outboxRepository = scope.ServiceProvider.GetRequiredService<IOutboxRepository>();
            var unpublished = outboxRepository.GetUnpublished();
            foreach (var msg in unpublished)
            {
                var resultMsg = new OrderPaymentResult(msg.OrderId, msg.Successed);
                await publisher.PublishAsync("order-payment-result", resultMsg);
                msg.Published = true;
                outboxRepository.Update(msg);
                outboxRepository.SaveChanges();
            }
            await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
        }
    }
}