using BookStore.Application.Common.Interfaces;
using BookStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Infrastructure.Persistence.Repositories;

public sealed class UserRepository : IUserRepository
{
    private readonly AppDbContext _db;
    public UserRepository(AppDbContext db) => _db = db;
    public Task<User?> GetByEmailAsync(string email, CancellationToken ct = default) => _db.Users.FirstOrDefaultAsync(x => x.Email == email, ct);
    public Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default) => _db.Users.FirstOrDefaultAsync(x => x.Id == id, ct);
    public Task<bool> EmailExistsAsync(string email, CancellationToken ct = default) => _db.Users.AnyAsync(x => x.Email == email, ct);
    public async Task AddAsync(User user, CancellationToken ct = default) => await _db.Users.AddAsync(user, ct);
    public Task SaveChangesAsync(CancellationToken ct = default) => _db.SaveChangesAsync(ct);
}

public sealed class BookRepository : IBookRepository
{
    private readonly AppDbContext _db;
    public BookRepository(AppDbContext db) => _db = db;
    public async Task<IReadOnlyList<Book>> SearchAsync(string? search, CancellationToken ct = default)
    {
        var q = _db.Books.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            q = q.Where(x => x.Title.ToLower().Contains(s) || x.Author.ToLower().Contains(s) || x.Isbn.ToLower().Contains(s));
        }
        return await q.OrderBy(x => x.Title).ToListAsync(ct);
    }
    public Task<Book?> GetByIdAsync(Guid id, CancellationToken ct = default) => _db.Books.FirstOrDefaultAsync(x => x.Id == id, ct);
    public Task<bool> IsbnExistsAsync(string isbn, Guid? excludeId = null, CancellationToken ct = default)
        => _db.Books.AnyAsync(x => x.Isbn == isbn && (excludeId == null || x.Id != excludeId), ct);
    public async Task AddAsync(Book book, CancellationToken ct = default) => await _db.Books.AddAsync(book, ct);
    public void Remove(Book book)
    {
        var carts = _db.CartItems.Where(x => x.BookId == book.Id).ToList();
        if (carts.Count > 0) _db.CartItems.RemoveRange(carts);
        var alerts = _db.InventoryAlerts.Where(x => x.BookId == book.Id).ToList();
        if (alerts.Count > 0) _db.InventoryAlerts.RemoveRange(alerts);
        _db.Books.Remove(book);
    }
    public Task SaveChangesAsync(CancellationToken ct = default) => _db.SaveChangesAsync(ct);
}

public sealed class CartRepository : ICartRepository
{
    private readonly AppDbContext _db;
    public CartRepository(AppDbContext db) => _db = db;
    public async Task<IReadOnlyList<CartItem>> GetByUserAsync(Guid userId, CancellationToken ct = default)
        => await _db.CartItems.Include(x => x.Book).Where(x => x.UserId == userId).ToListAsync(ct);
    public Task<CartItem?> GetByIdForUserAsync(Guid itemId, Guid userId, CancellationToken ct = default)
        => _db.CartItems.Include(x => x.Book).FirstOrDefaultAsync(x => x.Id == itemId && x.UserId == userId, ct);
    public Task<CartItem?> GetByUserAndBookAsync(Guid userId, Guid bookId, CancellationToken ct = default)
        => _db.CartItems.FirstOrDefaultAsync(x => x.UserId == userId && x.BookId == bookId, ct);
    public async Task AddAsync(CartItem item, CancellationToken ct = default) => await _db.CartItems.AddAsync(item, ct);
    public void Remove(CartItem item) => _db.CartItems.Remove(item);
    public void RemoveRange(IEnumerable<CartItem> items) => _db.CartItems.RemoveRange(items);
    public Task SaveChangesAsync(CancellationToken ct = default) => _db.SaveChangesAsync(ct);
}

public sealed class OrderRepository : IOrderRepository
{
    private readonly AppDbContext _db;
    public OrderRepository(AppDbContext db) => _db = db;
    public async Task AddAsync(Order order, CancellationToken ct = default) => await _db.Orders.AddAsync(order, ct);
    public async Task<IReadOnlyList<Order>> GetByUserAsync(Guid userId, CancellationToken ct = default)
        => await _db.Orders.AsNoTracking().Include(x => x.Items).Where(x => x.UserId == userId).OrderByDescending(x => x.CreatedAtUtc).ToListAsync(ct);
    public Task<Order?> GetByIdForUserAsync(Guid orderId, Guid userId, CancellationToken ct = default)
        => _db.Orders.AsNoTracking().Include(x => x.Items).FirstOrDefaultAsync(x => x.Id == orderId && x.UserId == userId, ct);
    public Task SaveChangesAsync(CancellationToken ct = default) => _db.SaveChangesAsync(ct);
}

public sealed class ReviewRepository : IReviewRepository
{
    private readonly AppDbContext _db;
    public ReviewRepository(AppDbContext db) => _db = db;
    public async Task<IReadOnlyList<BookReview>> GetByBookAsync(Guid bookId, CancellationToken ct = default)
        => await _db.BookReviews.AsNoTracking().Include(x => x.User)
            .Where(x => x.BookId == bookId).OrderByDescending(x => x.CreatedAtUtc).ToListAsync(ct);
    public Task<BookReview?> GetByUserAndBookAsync(Guid userId, Guid bookId, CancellationToken ct = default)
        => _db.BookReviews.FirstOrDefaultAsync(x => x.UserId == userId && x.BookId == bookId, ct);
    public async Task AddAsync(BookReview review, CancellationToken ct = default) => await _db.BookReviews.AddAsync(review, ct);
    public Task SaveChangesAsync(CancellationToken ct = default) => _db.SaveChangesAsync(ct);
}

public sealed class InventoryAlertRepository : IInventoryAlertRepository
{
    private readonly AppDbContext _db;
    public InventoryAlertRepository(AppDbContext db) => _db = db;
    public async Task<IReadOnlyList<InventoryAlert>> GetOpenAsync(CancellationToken ct = default)
        => await _db.InventoryAlerts.AsNoTracking().Where(x => x.AcknowledgedAtUtc == null)
            .OrderByDescending(x => x.CreatedAtUtc).ToListAsync(ct);
    public Task<InventoryAlert?> GetOpenByBookAsync(Guid bookId, CancellationToken ct = default)
        => _db.InventoryAlerts.FirstOrDefaultAsync(x => x.BookId == bookId && x.AcknowledgedAtUtc == null, ct);
    public Task<InventoryAlert?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => _db.InventoryAlerts.FirstOrDefaultAsync(x => x.Id == id, ct);
    public async Task AddAsync(InventoryAlert alert, CancellationToken ct = default) => await _db.InventoryAlerts.AddAsync(alert, ct);
    public Task SaveChangesAsync(CancellationToken ct = default) => _db.SaveChangesAsync(ct);
}
