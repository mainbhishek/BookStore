using System.ComponentModel.DataAnnotations;
using BookStore.Application.Common.Exceptions;
using BookStore.Application.Common.Interfaces;
using BookStore.Application.Inventory;
using BookStore.Domain.Entities;

namespace BookStore.Application.Orders;

public sealed class OrderItemDto
{
    public required Guid BookId { get; init; }
    public required string Title { get; init; }
    public required decimal UnitPrice { get; init; }
    public required int Quantity { get; init; }
}

public sealed class OrderDto
{
    public required Guid Id { get; init; }
    public required decimal TotalAmount { get; init; }
    public required string Status { get; init; }
    public required DateTime CreatedAtUtc { get; init; }
    public required string ShipName { get; init; }
    public required string ShipLine1 { get; init; }
    public string? ShipLine2 { get; init; }
    public required string ShipCity { get; init; }
    public required string ShipState { get; init; }
    public required string ShipPostalCode { get; init; }
    public required string ShipCountry { get; init; }
    public required string PaymentStatus { get; init; }
    public string? PaymentReference { get; init; }
    public string? CardLast4 { get; init; }
    public DateTime? PaidAtUtc { get; init; }
    public required bool ReceiptSent { get; init; }
    public required IReadOnlyList<OrderItemDto> Items { get; init; }
}

public sealed class CheckoutRequest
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

public interface IOrderService
{
    Task<OrderDto> CheckoutAsync(Guid userId, CheckoutRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<OrderDto>> GetMineAsync(Guid userId, CancellationToken ct = default);
    Task<OrderDto> GetMineAsync(Guid userId, Guid orderId, CancellationToken ct = default);
}

public sealed class OrderService : IOrderService
{
    private readonly ICartRepository _cart;
    private readonly IBookRepository _books;
    private readonly IOrderRepository _orders;
    private readonly IUserRepository _users;
    private readonly IPaymentProcessor _payments;
    private readonly IReceiptEmailSender _receipts;
    private readonly IInventoryAlertService _alerts;

    public OrderService(
        ICartRepository cart,
        IBookRepository books,
        IOrderRepository orders,
        IUserRepository users,
        IPaymentProcessor payments,
        IReceiptEmailSender receipts,
        IInventoryAlertService alerts)
    {
        _cart = cart;
        _books = books;
        _orders = orders;
        _users = users;
        _payments = payments;
        _receipts = receipts;
        _alerts = alerts;
    }

    public async Task<OrderDto> CheckoutAsync(Guid userId, CheckoutRequest request, CancellationToken ct = default)
    {
        var cartItems = await _cart.GetByUserAsync(userId, ct);
        if (cartItems.Count == 0) throw new ValidationAppException("Cart is empty.");

        var user = await _users.GetByIdAsync(userId, ct) ?? throw new NotFoundException("User was not found.");
        var order = new Order
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Status = OrderStatuses.Pending,
            CreatedAtUtc = DateTime.UtcNow,
            ShipName = request.ShipName.Trim(),
            ShipLine1 = request.ShipLine1.Trim(),
            ShipLine2 = string.IsNullOrWhiteSpace(request.ShipLine2) ? string.Empty : request.ShipLine2.Trim(),
            ShipCity = request.ShipCity.Trim(),
            ShipState = request.ShipState.Trim(),
            ShipPostalCode = request.ShipPostalCode.Trim(),
            ShipCountry = request.ShipCountry.Trim(),
            PaymentStatus = PaymentStatuses.Pending
        };

        foreach (var item in cartItems)
        {
            var book = await _books.GetByIdAsync(item.BookId, ct) ?? throw new NotFoundException("Book was not found.");
            if (book.Stock < item.Quantity) throw new ValidationAppException($"Not enough stock for '{book.Title}'.");
            order.Items.Add(new OrderItem
            {
                Id = Guid.NewGuid(),
                OrderId = order.Id,
                BookId = book.Id,
                Title = book.Title,
                UnitPrice = book.Price,
                Quantity = item.Quantity
            });
        }

        order.TotalAmount = order.Items.Sum(x => x.UnitPrice * x.Quantity);

        var payment = _payments.Charge(new PaymentChargeRequest
        {
            Amount = order.TotalAmount,
            CardNumber = request.CardNumber,
            ExpiryMonth = request.ExpiryMonth,
            ExpiryYear = request.ExpiryYear,
            Cvc = request.Cvc
        });

        if (!payment.Success)
            throw new ValidationAppException(payment.Error ?? "Payment failed.");

        order.PaymentStatus = PaymentStatuses.Paid;
        order.PaymentReference = payment.Reference;
        order.CardLast4 = payment.CardLast4;
        order.PaidAtUtc = DateTime.UtcNow;
        order.Status = OrderStatuses.Paid;

        foreach (var item in cartItems)
        {
            var book = await _books.GetByIdAsync(item.BookId, ct) ?? throw new NotFoundException("Book was not found.");
            book.Stock -= item.Quantity;
            book.UpdatedAtUtc = DateTime.UtcNow;
            await _alerts.EnsureLowStockAlertAsync(book, ct);
        }

        await _orders.AddAsync(order, ct);
        _cart.RemoveRange(cartItems);
        await _orders.SaveChangesAsync(ct);

        var receipt = await _receipts.SendAsync(new ReceiptEmailRequest
        {
            ToEmail = user.Email,
            ToName = user.DisplayName,
            Order = order
        }, ct);

        order.ReceiptSent = receipt.Sent;
        order.ReceiptPath = receipt.Path;
        await _orders.SaveChangesAsync(ct);

        return Map(order);
    }

    public async Task<IReadOnlyList<OrderDto>> GetMineAsync(Guid userId, CancellationToken ct = default)
        => (await _orders.GetByUserAsync(userId, ct)).Select(Map).ToList();

    public async Task<OrderDto> GetMineAsync(Guid userId, Guid orderId, CancellationToken ct = default)
        => Map(await _orders.GetByIdForUserAsync(orderId, userId, ct) ?? throw new NotFoundException("Order was not found."));

    private static OrderDto Map(Order o) => new()
    {
        Id = o.Id,
        TotalAmount = o.TotalAmount,
        Status = o.Status,
        CreatedAtUtc = o.CreatedAtUtc,
        ShipName = o.ShipName,
        ShipLine1 = o.ShipLine1,
        ShipLine2 = string.IsNullOrWhiteSpace(o.ShipLine2) ? null : o.ShipLine2,
        ShipCity = o.ShipCity,
        ShipState = o.ShipState,
        ShipPostalCode = o.ShipPostalCode,
        ShipCountry = o.ShipCountry,
        PaymentStatus = o.PaymentStatus,
        PaymentReference = o.PaymentReference,
        CardLast4 = o.CardLast4,
        PaidAtUtc = o.PaidAtUtc,
        ReceiptSent = o.ReceiptSent,
        Items = o.Items.Select(i => new OrderItemDto
        {
            BookId = i.BookId,
            Title = i.Title,
            UnitPrice = i.UnitPrice,
            Quantity = i.Quantity
        }).ToList()
    };
}
