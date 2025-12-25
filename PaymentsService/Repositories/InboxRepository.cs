using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
internal class InboxRepository : IInboxRepository
{
    private readonly AppDbContext _dbContext;
    public InboxRepository(AppDbContext dbContext) => _dbContext = dbContext;
    public PaymentInboxMessage? GetById(Guid id) => _dbContext.Inbox.FirstOrDefault(i => i.Id == id);
    public IEnumerable<PaymentInboxMessage> GetUnprocessed() => _dbContext.Inbox.Where(i => !i.Processed).ToList();
    public void Add(PaymentInboxMessage msg) => _dbContext.Inbox.Add(msg);
    public void Update(PaymentInboxMessage msg) => _dbContext.Inbox.Update(msg);
    public void SaveChanges() => _dbContext.SaveChanges();
    public void BeginTransaction() => _dbContext.Database.BeginTransaction();
    public void CommitTransaction() => _dbContext.Database.CurrentTransaction.Commit();
    public void RollbackTransaction() => _dbContext.Database.CurrentTransaction.Rollback();
}