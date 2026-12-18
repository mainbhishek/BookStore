using BookStore.Domain.Entities;

namespace BookStore.Application.Common.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task<User?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<bool> EmailExistsAsync(string email, CancellationToken ct = default);
    Task AddAsync(User user, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}

public interface IBookRepository
{
    Task<IReadOnlyList<Book>> SearchAsync(string? search, CancellationToken ct = default);
    Task<Book?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<bool> IsbnExistsAsync(string isbn, Guid? excludeId = null, CancellationToken ct = default);
    Task AddAsync(Book book, CancellationToken ct = default);
    void Remove(Book book);
    Task SaveChangesAsync(CancellationToken ct = default);
}

public interface ICartRepository
{
    Task<IReadOnlyList<CartItem>> GetByUserAsync(Guid userId, CancellationToken ct = default);
    Task<CartItem?> GetByIdForUserAsync(Guid itemId, Guid userId, CancellationToken ct = default);
    Task<CartItem?> GetByUserAndBookAsync(Guid userId, Guid bookId, CancellationToken ct = default);
    Task AddAsync(CartItem item, CancellationToken ct = default);
    void Remove(CartItem item);
    void RemoveRange(IEnumerable<CartItem> items);
    Task SaveChangesAsync(CancellationToken ct = default);
}

public interface IOrderRepository
{
    Task AddAsync(Order order, CancellationToken ct = default);
    Task<IReadOnlyList<Order>> GetByUserAsync(Guid userId, CancellationToken ct = default);
    Task<Order?> GetByIdForUserAsync(Guid orderId, Guid userId, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}

public interface IReviewRepository
{
    Task<IReadOnlyList<BookReview>> GetByBookAsync(Guid bookId, CancellationToken ct = default);
    Task<BookReview?> GetByUserAndBookAsync(Guid userId, Guid bookId, CancellationToken ct = default);
    Task AddAsync(BookReview review, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}

public interface IInventoryAlertRepository
{
    Task<IReadOnlyList<InventoryAlert>> GetOpenAsync(CancellationToken ct = default);
    Task<InventoryAlert?> GetOpenByBookAsync(Guid bookId, CancellationToken ct = default);
    Task<InventoryAlert?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task AddAsync(InventoryAlert alert, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}

public interface IPasswordHasher { string Hash(string password); bool Verify(string password, string hash); }
public interface IJwtTokenService { string CreateToken(User user); }

public sealed class PaymentChargeRequest
{
    public required decimal Amount { get; init; }
    public required string CardNumber { get; init; }
    public required string ExpiryMonth { get; init; }
    public required string ExpiryYear { get; init; }
    public required string Cvc { get; init; }
}

public sealed class PaymentChargeResult
{
    public required bool Success { get; init; }
    public string? Reference { get; init; }
    public string? CardLast4 { get; init; }
    public string? Error { get; init; }
}

public interface IPaymentProcessor
{
    PaymentChargeResult Charge(PaymentChargeRequest request);
}

public sealed class ReceiptEmailRequest
{
    public required string ToEmail { get; init; }
    public required string ToName { get; init; }
    public required Order Order { get; init; }
}

public sealed class ReceiptEmailResult
{
    public required bool Sent { get; init; }
    public string? Path { get; init; }
}

public interface IReceiptEmailSender
{
    Task<ReceiptEmailResult> SendAsync(ReceiptEmailRequest request, CancellationToken ct = default);
}
