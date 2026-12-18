namespace BookStore.Domain.Entities;

public class Order
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = OrderStatuses.Placed;
    public DateTime CreatedAtUtc { get; set; }

    public string ShipName { get; set; } = string.Empty;
    public string ShipLine1 { get; set; } = string.Empty;
    public string ShipLine2 { get; set; } = string.Empty;
    public string ShipCity { get; set; } = string.Empty;
    public string ShipState { get; set; } = string.Empty;
    public string ShipPostalCode { get; set; } = string.Empty;
    public string ShipCountry { get; set; } = string.Empty;

    public string PaymentStatus { get; set; } = PaymentStatuses.Pending;
    public string? PaymentReference { get; set; }
    public string? CardLast4 { get; set; }
    public DateTime? PaidAtUtc { get; set; }

    public bool ReceiptSent { get; set; }
    public string? ReceiptPath { get; set; }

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
    public const string Paid = "Paid";
    public const string Cancelled = "Cancelled";
}

public static class PaymentStatuses
{
    public const string Pending = "Pending";
    public const string Paid = "Paid";
    public const string Failed = "Failed";
}
