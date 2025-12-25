internal class PaymentOutboxMessage
{
    public int Id {  get; set; }
    public int OrderId { get; set; }
    public bool Successed { get; set; }
    public bool Published { get; set; }
    DateTime CreatedAt { get; init; } = DateTime.UtcNow;
    public PaymentOutboxMessage(int id, int orderId, bool successed, bool published)
    {
        Id = id;
        OrderId = orderId;
        Successed = successed;
        Published = published;
    }
}