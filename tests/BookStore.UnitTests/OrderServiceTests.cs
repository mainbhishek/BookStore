using BookStore.Application.Common.Exceptions;
using BookStore.Application.Common.Interfaces;
using BookStore.Application.Inventory;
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
    private readonly Mock<IUserRepository> _users = new();
    private readonly Mock<IPaymentProcessor> _payments = new();
    private readonly Mock<IReceiptEmailSender> _receipts = new();
    private readonly Mock<IInventoryAlertService> _alerts = new();
    private readonly OrderService _sut;

    public OrderServiceTests()
    {
        _sut = new OrderService(_cart.Object, _books.Object, _orders.Object, _users.Object, _payments.Object, _receipts.Object, _alerts.Object);
    }

    private static CheckoutRequest ValidCheckout() => new()
    {
        ShipName = "Abhishek",
        ShipLine1 = "12 MG Road",
        ShipCity = "Pune",
        ShipState = "MH",
        ShipPostalCode = "411001",
        ShipCountry = "India",
        CardNumber = "4242424242424242",
        ExpiryMonth = "12",
        ExpiryYear = "2030",
        Cvc = "123"
    };

    [Fact]
    public async Task CheckoutAsync_WhenCartEmpty_ThrowsValidation()
    {
        var userId = Guid.NewGuid();
        _cart.Setup(x => x.GetByUserAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<CartItem>());

        var act = async () => await _sut.CheckoutAsync(userId, ValidCheckout());

        await act.Should().ThrowAsync<ValidationAppException>().WithMessage("Cart is empty.");
    }

    [Fact]
    public async Task CheckoutAsync_WhenPaymentDeclined_ThrowsValidation()
    {
        var userId = Guid.NewGuid();
        var book = new Book { Id = Guid.NewGuid(), Title = "Clean Code", Price = 10m, Stock = 5 };
        var item = new CartItem { Id = Guid.NewGuid(), UserId = userId, BookId = book.Id, Quantity = 1, Book = book };
        _cart.Setup(x => x.GetByUserAsync(userId, It.IsAny<CancellationToken>())).ReturnsAsync(new List<CartItem> { item });
        _books.Setup(x => x.GetByIdAsync(book.Id, It.IsAny<CancellationToken>())).ReturnsAsync(book);
        _users.Setup(x => x.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new User { Id = userId, Email = "a@b.com", DisplayName = "A" });
        _payments.Setup(x => x.Charge(It.IsAny<PaymentChargeRequest>()))
            .Returns(new PaymentChargeResult { Success = false, Error = "Payment declined." });

        var act = async () => await _sut.CheckoutAsync(userId, ValidCheckout());

        await act.Should().ThrowAsync<ValidationAppException>().WithMessage("Payment declined.");
        book.Stock.Should().Be(5);
        _orders.Verify(x => x.AddAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CheckoutAsync_PlacesPaidOrderSendsReceiptAndClearsCart()
    {
        var userId = Guid.NewGuid();
        var book = new Book { Id = Guid.NewGuid(), Title = "Clean Code", Price = 10.50m, Stock = 5 };
        var item = new CartItem { Id = Guid.NewGuid(), UserId = userId, BookId = book.Id, Quantity = 2, Book = book };
        _cart.Setup(x => x.GetByUserAsync(userId, It.IsAny<CancellationToken>())).ReturnsAsync(new List<CartItem> { item });
        _books.Setup(x => x.GetByIdAsync(book.Id, It.IsAny<CancellationToken>())).ReturnsAsync(book);
        _users.Setup(x => x.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new User { Id = userId, Email = "buyer@test.com", DisplayName = "Buyer" });
        _payments.Setup(x => x.Charge(It.IsAny<PaymentChargeRequest>()))
            .Returns(new PaymentChargeResult { Success = true, Reference = "pay_demo", CardLast4 = "4242" });
        _receipts.Setup(x => x.SendAsync(It.IsAny<ReceiptEmailRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ReceiptEmailResult { Sent = true, Path = "receipt.html" });
        Order? saved = null;
        _orders.Setup(x => x.AddAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()))
            .Callback<Order, CancellationToken>((order, _) => saved = order)
            .Returns(Task.CompletedTask);
        _orders.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var result = await _sut.CheckoutAsync(userId, ValidCheckout());

        saved.Should().NotBeNull();
        saved!.Status.Should().Be(OrderStatuses.Paid);
        saved.PaymentStatus.Should().Be(PaymentStatuses.Paid);
        saved.ShipCity.Should().Be("Pune");
        saved.TotalAmount.Should().Be(21.00m);
        book.Stock.Should().Be(3);
        result.ReceiptSent.Should().BeTrue();
        result.CardLast4.Should().Be("4242");
        _cart.Verify(x => x.RemoveRange(It.Is<IEnumerable<CartItem>>(items => items.Contains(item))), Times.Once);
        _alerts.Verify(x => x.EnsureLowStockAlertAsync(book, It.IsAny<CancellationToken>()), Times.Once);
    }
}
