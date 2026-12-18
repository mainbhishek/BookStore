using BookStore.Application.Books;
using BookStore.Application.Common.Exceptions;
using BookStore.Application.Common.Interfaces;
using BookStore.Application.Inventory;
using BookStore.Domain.Entities;
using FluentAssertions;
using Moq;

namespace BookStore.UnitTests;

public class BookServiceTests
{
    private readonly Mock<IBookRepository> _books = new();
    private readonly Mock<IInventoryAlertService> _alerts = new();
    private readonly BookService _sut;

    public BookServiceTests() => _sut = new BookService(_books.Object, _alerts.Object);

    [Fact]
    public async Task Get_WhenMissing_ThrowsNotFound()
    {
        _books.Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync((Book?)null);
        var act = async () => await _sut.GetAsync(Guid.NewGuid());
        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Create_WhenIsbnExists_ThrowsConflict()
    {
        _books.Setup(x => x.IsbnExistsAsync("123", null, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        var act = async () => await _sut.CreateAsync(new UpsertBookRequest { Title = "T", Author = "A", Description = "D", Isbn = "123", Price = 10, Stock = 1 });
        await act.Should().ThrowAsync<ConflictException>();
    }
}
