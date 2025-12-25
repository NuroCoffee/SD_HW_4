internal interface IOrderRepository
{
    void AddOrder (Order order);
    void AddOutboxMessage(OrderOutboxMessage msg);
    Order? GetOrder(int orderId);
    List<Order> GetOrdersByUser(int userId);
    void UpdateOrderStatus(int orderId, Status status);
    IEnumerable<OrderOutboxMessage> GetUnpublishedOutbox();
    void MarkOutboxPublished(int id);
    void SaveChanges();
    void BeginTransaction();
    void CommitTransaction();
    void RollbackTransaction();
}