using BookStore.Application.Common.Exceptions;
using BookStore.Application.Common.Interfaces;
using BookStore.Application.Reviews;
using BookStore.Domain.Entities;
using FluentAssertions;
using Moq;

namespace BookStore.UnitTests;

public class ReviewServiceTests
{
    private readonly Mock<IReviewRepository> _reviews = new();
    private readonly Mock<IBookRepository> _books = new();
    private readonly Mock<IUserRepository> _users = new();
    private readonly ReviewService _sut;

    public ReviewServiceTests() => _sut = new ReviewService(_reviews.Object, _books.Object, _users.Object);

    [Fact]
    public async Task Create_WhenAlreadyReviewed_ThrowsConflict()
    {
        var userId = Guid.NewGuid();
        var bookId = Guid.NewGuid();
        _books.Setup(x => x.GetByIdAsync(bookId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Book { Id = bookId, Title = "T" });
        _users.Setup(x => x.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new User { Id = userId, DisplayName = "A", Email = "a@b.com" });
        _reviews.Setup(x => x.GetByUserAndBookAsync(userId, bookId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new BookReview { Id = Guid.NewGuid() });

        var act = async () => await _sut.CreateAsync(userId, bookId, new CreateReviewRequest { Rating = 5, Comment = "Great" });

        await act.Should().ThrowAsync<ConflictException>();
    }
}
