namespace BookStore.Domain.Entities;

public class InventoryAlert
{
    public Guid Id { get; set; }
    public Guid BookId { get; set; }
    public string BookTitle { get; set; } = string.Empty;
    public int Stock { get; set; }
    public int Threshold { get; set; } = 5;
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? AcknowledgedAtUtc { get; set; }

    public Book Book { get; set; } = null!;
}

public static class InventoryAlertDefaults
{
    public const int LowStockThreshold = 5;
}
