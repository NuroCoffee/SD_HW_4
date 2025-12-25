internal class Order
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public decimal Amount { get; set; }
    public string Description { get; set; }
    public Status Status { get; set; } = Status.NEW;
}