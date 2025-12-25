internal class OrderRepository : IOrderRepository
{
    private readonly AppDbContext _dbContext;
    public OrderRepository(AppDbContext dbContext) => _dbContext = dbContext;
    public void AddOrder(Order order) => _dbContext.Orders.Add(order);
    public void AddOutboxMessage(OrderOutboxMessage msg) => _dbContext.Outbox.Add(msg);
    public Order? GetOrder(int orderId) => _dbContext.Orders.Find(orderId);
    public List<Order> GetOrdersByUser(int userId) => _dbContext.Orders.Where(o => o.UserId == userId).ToList();
    public void UpdateOrderStatus (int orderId, Status status)
    {
        var order = _dbContext.Orders.Find(orderId);
        if (order != null) order.Status = status;
    }
    public IEnumerable<OrderOutboxMessage> GetUnpublishedOutbox() => _dbContext.Outbox.Where(o => !o.Published).ToList();
    public void MarkOutboxPublished(int id)
    {
        var msg = _dbContext.Outbox.Find(id);
        if (msg != null) msg.Published = true;
    }
    public void SaveChanges() => _dbContext.SaveChanges();
    public void BeginTransaction() => _dbContext.Database.BeginTransaction();
    public void CommitTransaction() => _dbContext.Database.CurrentTransaction.Commit();
    public void RollbackTransaction() => _dbContext.Database.CurrentTransaction.Rollback();
}