using Microsoft.EntityFrameworkCore;
using RabbitMQ.Client;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddDbContext<AppDbContext>(options => options.UseSqlite("Data Source=/app/data/payments.db"));

        services.AddScoped<IAccountRepository, AccountRepository>();
        services.AddScoped<IInboxRepository, InboxRepository>();
        services.AddScoped<IOutboxRepository, OutboxRepository>();

        services.AddScoped<AccountService>();
        services.AddScoped<PaymentProcessor>();
        services.AddSingleton<RabbitMqPublisher>();

        services.AddSingleton<IConnectionFactory>(a => new ConnectionFactory
        {
            HostName = "rabbitmq",
            UserName = "guest",
            Password = "guest"
        });

        services.AddHostedService<RabbitMqInitializer>();
        services.AddHostedService<InboxConsumer>();
        services.AddHostedService<OutboxPublisher>();
        services.AddHostedService<DatabaseMigrator>();

        return services;
    }
}