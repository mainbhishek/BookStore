using System.ComponentModel.DataAnnotations;
using BookStore.Application.Common.Exceptions;
using BookStore.Application.Common.Interfaces;
using BookStore.Application.Inventory;
using BookStore.Domain.Entities;

namespace BookStore.Application.Books;

public sealed class BookDto
{
    public required Guid Id { get; init; }
    public required string Title { get; init; }
    public required string Author { get; init; }
    public required string Description { get; init; }
    public required string Isbn { get; init; }
    public required decimal Price { get; init; }
    public required int Stock { get; init; }
}

public sealed class UpsertBookRequest
{
    [Required, MaxLength(200)] public string Title { get; set; } = string.Empty;
    [Required, MaxLength(150)] public string Author { get; set; } = string.Empty;
    [Required, MaxLength(2000)] public string Description { get; set; } = string.Empty;
    [Required, MaxLength(32)] public string Isbn { get; set; } = string.Empty;
    [Range(0.01, 100000)] public decimal Price { get; set; }
    [Range(0, 100000)] public int Stock { get; set; }
}

public interface IBookService
{
    Task<IReadOnlyList<BookDto>> SearchAsync(string? search, CancellationToken ct = default);
    Task<BookDto> GetAsync(Guid id, CancellationToken ct = default);
    Task<BookDto> CreateAsync(UpsertBookRequest request, CancellationToken ct = default);
    Task<BookDto> UpdateAsync(Guid id, UpsertBookRequest request, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}

public sealed class BookService : IBookService
{
    private readonly IBookRepository _books;
    private readonly IInventoryAlertService _alerts;

    public BookService(IBookRepository books, IInventoryAlertService alerts)
    {
        _books = books;
        _alerts = alerts;
    }

    public async Task<IReadOnlyList<BookDto>> SearchAsync(string? search, CancellationToken ct = default)
        => (await _books.SearchAsync(search, ct)).Select(Map).ToList();

    public async Task<BookDto> GetAsync(Guid id, CancellationToken ct = default)
        => Map(await _books.GetByIdAsync(id, ct) ?? throw new NotFoundException("Book was not found."));

    public async Task<BookDto> CreateAsync(UpsertBookRequest request, CancellationToken ct = default)
    {
        var isbn = request.Isbn.Trim();
        if (await _books.IsbnExistsAsync(isbn, null, ct)) throw new ConflictException("ISBN already exists.");
        var book = new Book
        {
            Id = Guid.NewGuid(), Title = request.Title.Trim(), Author = request.Author.Trim(),
            Description = request.Description.Trim(), Isbn = isbn, Price = request.Price, Stock = request.Stock,
            CreatedAtUtc = DateTime.UtcNow
        };
        await _books.AddAsync(book, ct);
        await _alerts.EnsureLowStockAlertAsync(book, ct);
        await _books.SaveChangesAsync(ct);
        return Map(book);
    }

    public async Task<BookDto> UpdateAsync(Guid id, UpsertBookRequest request, CancellationToken ct = default)
    {
        var book = await _books.GetByIdAsync(id, ct) ?? throw new NotFoundException("Book was not found.");
        var isbn = request.Isbn.Trim();
        if (await _books.IsbnExistsAsync(isbn, id, ct)) throw new ConflictException("ISBN already exists.");
        book.Title = request.Title.Trim();
        book.Author = request.Author.Trim();
        book.Description = request.Description.Trim();
        book.Isbn = isbn;
        book.Price = request.Price;
        book.Stock = request.Stock;
        book.UpdatedAtUtc = DateTime.UtcNow;
        await _alerts.EnsureLowStockAlertAsync(book, ct);
        await _books.SaveChangesAsync(ct);
        return Map(book);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var book = await _books.GetByIdAsync(id, ct) ?? throw new NotFoundException("Book was not found.");
        _books.Remove(book);
        await _books.SaveChangesAsync(ct);
    }

    private static BookDto Map(Book b) => new()
    {
        Id = b.Id, Title = b.Title, Author = b.Author, Description = b.Description,
        Isbn = b.Isbn, Price = b.Price, Stock = b.Stock
    };
}
