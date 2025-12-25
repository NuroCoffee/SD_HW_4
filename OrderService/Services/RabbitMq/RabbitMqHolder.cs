using RabbitMQ.Client;

internal static class RabbitMqHolder
{
    public static IConnection? Connection { get; set; }
    public static IChannel? Channel { get; set; }
}