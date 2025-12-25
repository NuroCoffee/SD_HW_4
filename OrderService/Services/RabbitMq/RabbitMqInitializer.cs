using RabbitMQ.Client;
internal class RabbitMqInitializer : BackgroundService
{
    private readonly IConnectionFactory _factory;
    public RabbitMqInitializer(IConnectionFactory factory) => _factory = factory;
    protected override async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                RabbitMqHolder.Connection = await _factory.CreateConnectionAsync(cancellationToken);
                RabbitMqHolder.Channel = await RabbitMqHolder.Connection.CreateChannelAsync(cancellationToken: cancellationToken);
                await RabbitMqHolder.Channel.QueueDeclareAsync("pay-order", true, false, false, null, cancellationToken: cancellationToken);
                await RabbitMqHolder.Channel.QueueDeclareAsync("order-payment-result", true, false, false, null, cancellationToken: cancellationToken);
                return;
            } catch { await Task.Delay(5000, cancellationToken); }
        }
    }
}