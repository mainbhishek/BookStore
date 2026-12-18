using System.ComponentModel.DataAnnotations;

namespace BookStore.Web.Models;

public sealed class LoginFormModel
{
    [Required, EmailAddress] public string Email { get; set; } = string.Empty;
    [Required] public string Password { get; set; } = string.Empty;
}

public sealed class RegisterFormModel
{
    [Required, EmailAddress, MaxLength(256)] public string Email { get; set; } = string.Empty;
    [Required, MinLength(8), MaxLength(100)] public string Password { get; set; } = string.Empty;
    [Required, MinLength(2), MaxLength(100)] public string DisplayName { get; set; } = string.Empty;
}

public sealed class AuthResponseDto
{
    public string AccessToken { get; set; } = string.Empty;
    public DateTime ExpiresAtUtc { get; set; }
    public Guid UserId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string Role { get; set; } = "Customer";
}

public sealed class BookDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Isbn { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Stock { get; set; }
}

public sealed class BookFormModel
{
    [Required, MaxLength(200)] public string Title { get; set; } = string.Empty;
    [Required, MaxLength(150)] public string Author { get; set; } = string.Empty;
    [Required, MaxLength(2000)] public string Description { get; set; } = string.Empty;
    [Required, MaxLength(32)] public string Isbn { get; set; } = string.Empty;
    [Range(0.01, 100000)] public decimal Price { get; set; }
    [Range(0, 100000)] public int Stock { get; set; }
}

public sealed class CartItemDto
{
    public Guid Id { get; set; }
    public Guid BookId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal LineTotal => UnitPrice * Quantity;
}

public sealed class CartDto
{
    public List<CartItemDto> Items { get; set; } = [];
    public decimal Total => Items.Sum(x => x.LineTotal);
}

public sealed class CheckoutFormModel
{
    [Required, MaxLength(120)] public string ShipName { get; set; } = string.Empty;
    [Required, MaxLength(200)] public string ShipLine1 { get; set; } = string.Empty;
    [MaxLength(200)] public string? ShipLine2 { get; set; }
    [Required, MaxLength(100)] public string ShipCity { get; set; } = string.Empty;
    [Required, MaxLength(100)] public string ShipState { get; set; } = string.Empty;
    [Required, MaxLength(32)] public string ShipPostalCode { get; set; } = string.Empty;
    [Required, MaxLength(100)] public string ShipCountry { get; set; } = "India";
    [Required, MaxLength(32)] public string CardNumber { get; set; } = string.Empty;
    [Required, MaxLength(2)] public string ExpiryMonth { get; set; } = string.Empty;
    [Required, MaxLength(4)] public string ExpiryYear { get; set; } = string.Empty;
    [Required, MaxLength(4)] public string Cvc { get; set; } = string.Empty;
}

public sealed class OrderDto
{
    public Guid Id { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
    public string ShipName { get; set; } = string.Empty;
    public string ShipLine1 { get; set; } = string.Empty;
    public string? ShipLine2 { get; set; }
    public string ShipCity { get; set; } = string.Empty;
    public string ShipState { get; set; } = string.Empty;
    public string ShipPostalCode { get; set; } = string.Empty;
    public string ShipCountry { get; set; } = string.Empty;
    public string PaymentStatus { get; set; } = string.Empty;
    public string? PaymentReference { get; set; }
    public string? CardLast4 { get; set; }
    public DateTime? PaidAtUtc { get; set; }
    public bool ReceiptSent { get; set; }
    public List<OrderItemDto> Items { get; set; } = [];
}

public sealed class OrderItemDto
{
    public Guid BookId { get; set; }
    public string Title { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
}

public sealed class ReviewDto
{
    public Guid Id { get; set; }
    public Guid BookId { get; set; }
    public string AuthorName { get; set; } = string.Empty;
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
}

public sealed class ReviewFormModel
{
    [Range(1, 5)] public int Rating { get; set; } = 5;
    [Required, MaxLength(2000)] public string Comment { get; set; } = string.Empty;
}

public sealed class InventoryAlertDto
{
    public Guid Id { get; set; }
    public Guid BookId { get; set; }
    public string BookTitle { get; set; } = string.Empty;
    public int Stock { get; set; }
    public int Threshold { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? AcknowledgedAtUtc { get; set; }
}

public sealed class ApiErrorDto
{
    public int Status { get; set; }
    public string? Error { get; set; }
    public string? Title { get; set; }
    public Dictionary<string, string[]>? Errors { get; set; }
}
