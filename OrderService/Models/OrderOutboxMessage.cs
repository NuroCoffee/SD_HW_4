using System.ComponentModel;

internal class OrderOutboxMessage
{
    public int Id { get; set; }
    public Guid MsgId { get; set; }
    public int OrderId { get; set; }
    public int UserId { get; set; }
    public decimal Amount { get; set; }
    public bool Published { get; set; } = false;
}