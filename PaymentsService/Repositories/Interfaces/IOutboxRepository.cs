internal interface IOutboxRepository
{
    PaymentOutboxMessage? GetById(int id);
    IEnumerable<PaymentOutboxMessage> GetUnpublished();
    void Add(PaymentOutboxMessage message);
    void Update (PaymentOutboxMessage message);
    void SaveChanges();
}