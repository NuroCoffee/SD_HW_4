using Microsoft.EntityFrameworkCore;
internal class OutboxRepository : IOutboxRepository
{
    private readonly AppDbContext _dbContext;
    public OutboxRepository(AppDbContext dbContext) => _dbContext = dbContext;
    public PaymentOutboxMessage? GetById (int id) => _dbContext.Outbox.FirstOrDefault(o => o.Id == id);
    public IEnumerable<PaymentOutboxMessage> GetUnpublished() => _dbContext.Outbox.Where(o  => !o.Published).ToList();
    public void Add(PaymentOutboxMessage msg) => _dbContext.Outbox.Add(msg);
    public void Update(PaymentOutboxMessage msg) => _dbContext.Outbox.Update(msg);
    public void SaveChanges() => _dbContext.SaveChanges();
}