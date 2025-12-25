internal class PaymentInboxMessage
{
    public Guid Id { get; set; }
    public int UserId { get; set; }
    public int OrderId { get; set; }
    public decimal Amount { get; set; }
    public DateTime ReceivedAt { get; init; } = DateTime.UtcNow;
    public bool Processed { get; set; }
    public DateTime? ProcessedAt { get; set; }
    public PaymentInboxMessage(Guid id, int userId, int orderId, decimal amount, bool processed, DateTime? processedAt)
    {
        Id = id;
        UserId = userId;
        OrderId = orderId;
        Amount = amount;
        Processed = processed;
        ProcessedAt = processedAt;
    }
}