using System.ComponentModel.DataAnnotations;
using BookStore.Application.Common.Exceptions;
using BookStore.Application.Common.Interfaces;
using BookStore.Domain.Entities;

namespace BookStore.Application.Cart;

public sealed class CartItemDto
{
    public required Guid Id { get; init; }
    public required Guid BookId { get; init; }
    public required string Title { get; init; }
    public required string Author { get; init; }
    public required decimal UnitPrice { get; init; }
    public required int Quantity { get; init; }
}

public sealed class CartDto { public required IReadOnlyList<CartItemDto> Items { get; init; } }

public sealed class AddCartItemRequest
{
    [Required] public Guid BookId { get; set; }
    [Range(1, 100)] public int Quantity { get; set; } = 1;
}

public sealed class UpdateCartItemRequest { [Range(1, 100)] public int Quantity { get; set; } }

public interface ICartService
{
    Task<CartDto> GetAsync(Guid userId, CancellationToken ct = default);
    Task<CartDto> AddAsync(Guid userId, AddCartItemRequest request, CancellationToken ct = default);
    Task<CartDto> UpdateAsync(Guid userId, Guid itemId, UpdateCartItemRequest request, CancellationToken ct = default);
    Task RemoveAsync(Guid userId, Guid itemId, CancellationToken ct = default);
}

public sealed class CartService : ICartService
{
    private readonly ICartRepository _cart;
    private readonly IBookRepository _books;
    private readonly IUserRepository _users;

    public CartService(ICartRepository cart, IBookRepository books, IUserRepository users)
    {
        _cart = cart;
        _books = books;
        _users = users;
    }

    public async Task<CartDto> GetAsync(Guid userId, CancellationToken ct = default)
    {
        await EnsureUserAsync(userId, ct);
        return Map(await _cart.GetByUserAsync(userId, ct));
    }

    public async Task<CartDto> AddAsync(Guid userId, AddCartItemRequest request, CancellationToken ct = default)
    {
        await EnsureUserAsync(userId, ct);
        var book = await _books.GetByIdAsync(request.BookId, ct) ?? throw new NotFoundException("Book was not found.");
        if (book.Stock < request.Quantity) throw new ValidationAppException("Not enough stock.");
        var existing = await _cart.GetByUserAndBookAsync(userId, book.Id, ct);
        if (existing is null)
        {
            await _cart.AddAsync(new CartItem
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                BookId = book.Id,
                Quantity = request.Quantity
            }, ct);
        }
        else
        {
            var next = existing.Quantity + request.Quantity;
            if (book.Stock < next) throw new ValidationAppException("Not enough stock.");
            existing.Quantity = next;
        }
        await _cart.SaveChangesAsync(ct);
        return await GetAsync(userId, ct);
    }

    public async Task<CartDto> UpdateAsync(Guid userId, Guid itemId, UpdateCartItemRequest request, CancellationToken ct = default)
    {
        await EnsureUserAsync(userId, ct);
        var item = await _cart.GetByIdForUserAsync(itemId, userId, ct) ?? throw new NotFoundException("Cart item was not found.");
        var book = await _books.GetByIdAsync(item.BookId, ct) ?? throw new NotFoundException("Book was not found.");
        if (book.Stock < request.Quantity) throw new ValidationAppException("Not enough stock.");
        item.Quantity = request.Quantity;
        await _cart.SaveChangesAsync(ct);
        return await GetAsync(userId, ct);
    }

    public async Task RemoveAsync(Guid userId, Guid itemId, CancellationToken ct = default)
    {
        await EnsureUserAsync(userId, ct);
        var item = await _cart.GetByIdForUserAsync(itemId, userId, ct) ?? throw new NotFoundException("Cart item was not found.");
        _cart.Remove(item);
        await _cart.SaveChangesAsync(ct);
    }

    private async Task EnsureUserAsync(Guid userId, CancellationToken ct)
    {
        if (await _users.GetByIdAsync(userId, ct) is null)
            throw new UnauthorizedAppException("Your session is no longer valid. Please sign out and sign in again.");
    }

    private static CartDto Map(IReadOnlyList<CartItem> items) => new()
    {
        Items = items.Select(i => new CartItemDto
        {
            Id = i.Id,
            BookId = i.BookId,
            Title = i.Book.Title,
            Author = i.Book.Author,
            UnitPrice = i.Book.Price,
            Quantity = i.Quantity
        }).ToList()
    };
}
