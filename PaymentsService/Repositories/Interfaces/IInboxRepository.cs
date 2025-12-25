internal interface IInboxRepository
{
    PaymentInboxMessage? GetById(Guid id);
    IEnumerable<PaymentInboxMessage> GetUnprocessed();
    void Add(PaymentInboxMessage message);
    void Update(PaymentInboxMessage message);
    void SaveChanges();
    void BeginTransaction();
    void CommitTransaction();
    void RollbackTransaction();
}