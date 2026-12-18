using System.ComponentModel.DataAnnotations;
using BookStore.Application.Common.Exceptions;
using BookStore.Application.Common.Interfaces;
using BookStore.Domain.Entities;

namespace BookStore.Application.Reviews;

public sealed class ReviewDto
{
    public required Guid Id { get; init; }
    public required Guid BookId { get; init; }
    public required string AuthorName { get; init; }
    public required int Rating { get; init; }
    public required string Comment { get; init; }
    public required DateTime CreatedAtUtc { get; init; }
}

public sealed class CreateReviewRequest
{
    [Range(1, 5)] public int Rating { get; set; }
    [Required, MaxLength(2000)] public string Comment { get; set; } = string.Empty;
}

public interface IReviewService
{
    Task<IReadOnlyList<ReviewDto>> GetForBookAsync(Guid bookId, CancellationToken ct = default);
    Task<ReviewDto> CreateAsync(Guid userId, Guid bookId, CreateReviewRequest request, CancellationToken ct = default);
}

public sealed class ReviewService : IReviewService
{
    private readonly IReviewRepository _reviews;
    private readonly IBookRepository _books;
    private readonly IUserRepository _users;

    public ReviewService(IReviewRepository reviews, IBookRepository books, IUserRepository users)
    {
        _reviews = reviews;
        _books = books;
        _users = users;
    }

    public async Task<IReadOnlyList<ReviewDto>> GetForBookAsync(Guid bookId, CancellationToken ct = default)
    {
        _ = await _books.GetByIdAsync(bookId, ct) ?? throw new NotFoundException("Book was not found.");
        return (await _reviews.GetByBookAsync(bookId, ct)).Select(Map).ToList();
    }

    public async Task<ReviewDto> CreateAsync(Guid userId, Guid bookId, CreateReviewRequest request, CancellationToken ct = default)
    {
        _ = await _books.GetByIdAsync(bookId, ct) ?? throw new NotFoundException("Book was not found.");
        var user = await _users.GetByIdAsync(userId, ct) ?? throw new NotFoundException("User was not found.");
        if (await _reviews.GetByUserAndBookAsync(userId, bookId, ct) is not null)
            throw new ConflictException("You already reviewed this book.");

        var comment = request.Comment.Trim();
        if (comment.Length == 0) throw new ValidationAppException("Comment is required.");

        var review = new BookReview
        {
            Id = Guid.NewGuid(),
            BookId = bookId,
            UserId = userId,
            Rating = request.Rating,
            Comment = comment,
            CreatedAtUtc = DateTime.UtcNow
        };

        await _reviews.AddAsync(review, ct);
        await _reviews.SaveChangesAsync(ct);
        return new ReviewDto
        {
            Id = review.Id,
            BookId = review.BookId,
            AuthorName = user.DisplayName,
            Rating = review.Rating,
            Comment = review.Comment,
            CreatedAtUtc = review.CreatedAtUtc
        };
    }

    private static ReviewDto Map(BookReview r) => new()
    {
        Id = r.Id,
        BookId = r.BookId,
        AuthorName = r.User?.DisplayName ?? "Customer",
        Rating = r.Rating,
        Comment = r.Comment,
        CreatedAtUtc = r.CreatedAtUtc
    };
}
