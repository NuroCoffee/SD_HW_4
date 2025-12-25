using Microsoft.EntityFrameworkCore;
using RabbitMQ.Client;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddDbContext<AppDbContext>(options => options.UseSqlite("Data Source=/app/data/orders.db"));

        services.AddScoped<IOrderRepository, OrderRepository>();

        services.AddScoped<OrdersService>();

        services.AddSingleton<IConnectionFactory>(a => new ConnectionFactory
        {
            HostName = "rabbitmq",
            UserName = "guest",
            Password = "guest"
        });

        services.AddHostedService<RabbitMqInitializer>();
        services.AddHostedService<OutboxPublisher>();
        services.AddHostedService<PaymentResultConsumer>();
        services.AddHostedService<DatabaseMigrator>();

        return services;
    }
}