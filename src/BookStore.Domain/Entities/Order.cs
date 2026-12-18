namespace BookStore.Domain.Entities;
public class Order
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = OrderStatuses.Placed;
    public DateTime CreatedAtUtc { get; set; }
    public User User { get; set; } = null!;
    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}
public class OrderItem
{
    public Guid Id { get; set; }
    public Guid OrderId { get; set; }
    public Guid BookId { get; set; }
    public string Title { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public Order Order { get; set; } = null!;
}
public static class OrderStatuses
{
    public const string Pending = "Pending";
    public const string Placed = "Placed";
    public const string Cancelled = "Cancelled";
}