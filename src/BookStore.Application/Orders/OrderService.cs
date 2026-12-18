using BookStore.Application.Common.Exceptions;
using BookStore.Application.Common.Interfaces;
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
    public required IReadOnlyList<OrderItemDto> Items { get; init; }
}
public interface IOrderService
{
    Task<OrderDto> CheckoutAsync(Guid userId, CancellationToken ct = default);
    Task<IReadOnlyList<OrderDto>> GetMineAsync(Guid userId, CancellationToken ct = default);
    Task<OrderDto> GetMineAsync(Guid userId, Guid orderId, CancellationToken ct = default);
}
public sealed class OrderService : IOrderService
{
    private readonly ICartRepository _cart; private readonly IBookRepository _books; private readonly IOrderRepository _orders;
    public OrderService(ICartRepository cart, IBookRepository books, IOrderRepository orders)
    { _cart = cart; _books = books; _orders = orders; }

    public async Task<OrderDto> CheckoutAsync(Guid userId, CancellationToken ct = default)
    {
        var cartItems = await _cart.GetByUserAsync(userId, ct);
        if (cartItems.Count == 0) throw new ValidationAppException("Cart is empty.");
        var order = new Order { Id = Guid.NewGuid(), UserId = userId, Status = OrderStatuses.Placed, CreatedAtUtc = DateTime.UtcNow };
        foreach (var item in cartItems)
        {
            var book = await _books.GetByIdAsync(item.BookId, ct) ?? throw new NotFoundException("Book was not found.");
            if (book.Stock < item.Quantity) throw new ValidationAppException($"Not enough stock for '{book.Title}'.");
            book.Stock -= item.Quantity; book.UpdatedAtUtc = DateTime.UtcNow;
            order.Items.Add(new OrderItem
            {
                Id = Guid.NewGuid(), OrderId = order.Id, BookId = book.Id, Title = book.Title,
                UnitPrice = book.Price, Quantity = item.Quantity
            });
        }
        order.TotalAmount = order.Items.Sum(x => x.UnitPrice * x.Quantity);
        await _orders.AddAsync(order, ct);
        _cart.RemoveRange(cartItems);
        await _orders.SaveChangesAsync(ct);
        await _cart.SaveChangesAsync(ct);
        await _books.SaveChangesAsync(ct);
        return Map(order);
    }

    public async Task<IReadOnlyList<OrderDto>> GetMineAsync(Guid userId, CancellationToken ct = default)
        => (await _orders.GetByUserAsync(userId, ct)).Select(Map).ToList();

    public async Task<OrderDto> GetMineAsync(Guid userId, Guid orderId, CancellationToken ct = default)
        => Map(await _orders.GetByIdForUserAsync(orderId, userId, ct) ?? throw new NotFoundException("Order was not found."));

    private static OrderDto Map(Order o) => new()
    {
        Id = o.Id, TotalAmount = o.TotalAmount, Status = o.Status, CreatedAtUtc = o.CreatedAtUtc,
        Items = o.Items.Select(i => new OrderItemDto { BookId = i.BookId, Title = i.Title, UnitPrice = i.UnitPrice, Quantity = i.Quantity }).ToList()
    };
}