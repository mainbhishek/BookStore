using BookStore.Application.Auth;
using BookStore.Application.Books;
using BookStore.Application.Cart;
using BookStore.Application.Orders;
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
        return services;
    }
}