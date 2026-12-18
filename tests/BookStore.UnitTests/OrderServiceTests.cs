using BookStore.Application.Common.Exceptions;
using BookStore.Application.Common.Interfaces;
using BookStore.Application.Orders;
using BookStore.Domain.Entities;
using FluentAssertions;
using Moq;

namespace BookStore.UnitTests;

public class OrderServiceTests
{
    private readonly Mock<ICartRepository> _cart = new();
    private readonly Mock<IBookRepository> _books = new();
    private readonly Mock<IOrderRepository> _orders = new();
    private readonly OrderService _sut;

    public OrderServiceTests()
    {
        _sut = new OrderService(_cart.Object, _books.Object, _orders.Object);
    }

    [Fact]
    public async Task CheckoutAsync_WhenCartEmpty_ThrowsValidation()
    {
        var userId = Guid.NewGuid();
        _cart.Setup(x => x.GetByUserAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<CartItem>());

        var act = async () => await _sut.CheckoutAsync(userId);

        await act.Should().ThrowAsync<ValidationAppException>().WithMessage("Cart is empty.");
    }

    [Fact]
    public async Task CheckoutAsync_WhenStockInsufficient_ThrowsValidation()
    {
        var userId = Guid.NewGuid();
        var book = new Book { Id = Guid.NewGuid(), Title = "Clean Code", Price = 10m, Stock = 1 };
        var item = new CartItem { Id = Guid.NewGuid(), UserId = userId, BookId = book.Id, Quantity = 2, Book = book };
        _cart.Setup(x => x.GetByUserAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<CartItem> { item });
        _books.Setup(x => x.GetByIdAsync(book.Id, It.IsAny<CancellationToken>())).ReturnsAsync(book);

        var act = async () => await _sut.CheckoutAsync(userId);

        await act.Should().ThrowAsync<ValidationAppException>();
        book.Stock.Should().Be(1);
        _orders.Verify(x => x.AddAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CheckoutAsync_PlacesOrderReducesStockAndClearsCart()
    {
        var userId = Guid.NewGuid();
        var book = new Book { Id = Guid.NewGuid(), Title = "Clean Code", Price = 10.50m, Stock = 5 };
        var item = new CartItem { Id = Guid.NewGuid(), UserId = userId, BookId = book.Id, Quantity = 2, Book = book };
        _cart.Setup(x => x.GetByUserAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<CartItem> { item });
        _books.Setup(x => x.GetByIdAsync(book.Id, It.IsAny<CancellationToken>())).ReturnsAsync(book);
        Order? saved = null;
        _orders.Setup(x => x.AddAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()))
            .Callback<Order, CancellationToken>((order, _) => saved = order)
            .Returns(Task.CompletedTask);
        _orders.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        _cart.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        _books.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var result = await _sut.CheckoutAsync(userId);

        saved.Should().NotBeNull();
        saved!.Status.Should().Be(OrderStatuses.Placed);
        saved.TotalAmount.Should().Be(21.00m);
        saved.Items.Should().ContainSingle();
        book.Stock.Should().Be(3);
        result.Status.Should().Be("Placed");
        result.Items.Single().Title.Should().Be("Clean Code");
        _cart.Verify(x => x.RemoveRange(It.Is<IEnumerable<CartItem>>(items => items.Contains(item))), Times.Once);
    }
}