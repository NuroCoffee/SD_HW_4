using System.Transactions;

internal class PaymentProcessor
{
    private readonly IAccountRepository _accountRepository;
    private readonly IInboxRepository _inboxRepository;
    private readonly IOutboxRepository _outboxRepository;
    public PaymentProcessor(IAccountRepository accounts, IInboxRepository inbox, IOutboxRepository outbox)
    {
        _accountRepository = accounts;
        _inboxRepository = inbox;
        _outboxRepository = outbox;
    }
    public void ProcessPayment (OrderPaymentCommand cmd)
    {
        var existing = _inboxRepository.GetById(cmd.Id);
        if (existing != null && existing.Processed) return;
        _inboxRepository.BeginTransaction();
        try
        {
            if (existing == null)
            {
                var inboxMsg = new PaymentInboxMessage(cmd.Id, cmd.UserId, cmd.OrderId, cmd.Amount, false, null);
                _inboxRepository.Add(inboxMsg);
                _inboxRepository.SaveChanges();
            }
            int result = _accountRepository.UpdateBalance(cmd.UserId, -cmd.Amount);
            bool successed = result > 0;
            _accountRepository.SaveChanges();
            var outboxMsg = new PaymentOutboxMessage(0, cmd.OrderId, successed, false);
            _outboxRepository.Add(outboxMsg);
            var updateInboxMsg = _inboxRepository.GetById(cmd.Id);
            updateInboxMsg.Processed = true;
            updateInboxMsg.ProcessedAt = DateTime.UtcNow;
            _inboxRepository.Update(updateInboxMsg);
            _inboxRepository.SaveChanges();
            _inboxRepository.CommitTransaction();
        }
        catch
        {
            _inboxRepository.RollbackTransaction();
            throw;
        }
    }
}