using BookStore.Application.Auth;
using BookStore.Application.Books;
using BookStore.Application.Cart;
using BookStore.Application.Inventory;
using BookStore.Application.Orders;
using BookStore.Application.Reviews;
using Microsoft.Extensions.DependencyInjection;

namespace BookStore.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IBookService, BookService>();
        services.AddScoped<ICartService, CartService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IReviewService, ReviewService>();
        services.AddScoped<IInventoryAlertService, InventoryAlertService>();
        return services;
    }
}
