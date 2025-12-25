using System.Transactions;

internal class OrdersService
{
    private readonly IOrderRepository _orderRepository;
    public OrdersService(IOrderRepository orderRepository) => _orderRepository = orderRepository;
    public Order CreateOrder(int userId, decimal amount, string description)
    {
        var order = new Order
        {
            UserId = userId,
            Amount = amount,
            Description = description
        };
        var msgId = Guid.NewGuid();
        var outboxMsg = new OrderOutboxMessage
        {
            MsgId = msgId,
            UserId = userId,
            Amount = amount
        };
        _orderRepository.BeginTransaction();
        try
        {
            _orderRepository.AddOrder(order);
            _orderRepository.SaveChanges();
            outboxMsg.OrderId = order.Id;
            _orderRepository.AddOutboxMessage(outboxMsg);
            _orderRepository.SaveChanges();
            _orderRepository.CommitTransaction();
        }
        catch
        {
            _orderRepository.RollbackTransaction();
            throw;
        }
        return order;
    }
    public List<Order> GetOrdersByUser(int userId) => _orderRepository.GetOrdersByUser(userId);
    public Order? GetOrder(int orderId) => _orderRepository.GetOrder(orderId);
}