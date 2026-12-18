using BookStore.Application.Common.Interfaces;
using BookStore.Domain.Entities;
using BookStore.Infrastructure.Email;
using BookStore.Infrastructure.Payments;
using BookStore.Infrastructure.Persistence;
using BookStore.Infrastructure.Persistence.Repositories;
using BookStore.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BookStore.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        services.AddDbContext<AppDbContext>(o => o.UseSqlite(configuration.GetConnectionString("Default") ?? "Data Source=bookstore.db"));
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IBookRepository, BookRepository>();
        services.AddScoped<ICartRepository, CartRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IReviewRepository, ReviewRepository>();
        services.AddScoped<IInventoryAlertRepository, InventoryAlertRepository>();
        services.AddSingleton<IPasswordHasher, BcryptPasswordHasher>();
        services.AddSingleton<IJwtTokenService, JwtTokenService>();
        services.AddSingleton<IPaymentProcessor, SimulatedPaymentProcessor>();
        services.AddSingleton<IReceiptEmailSender, FileReceiptEmailSender>();
        return services;
    }

    public static async Task SeedAsync(AppDbContext db, IPasswordHasher hasher)
    {
        if (!await db.Users.AnyAsync())
        {
            db.Users.Add(new User
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                Email = "admin@bookstore.local", DisplayName = "Store Admin", Role = Roles.Admin,
                PasswordHash = hasher.Hash("Admin123!"), CreatedAtUtc = DateTime.UtcNow
            });
        }
        if (!await db.Books.AnyAsync())
        {
            db.Books.AddRange(
                new Book { Id = Guid.NewGuid(), Title = "Clean Code", Author = "Robert C. Martin", Description = "A handbook of agile software craftsmanship.", Isbn = "9780132350884", Price = 34.99m, Stock = 12, CreatedAtUtc = DateTime.UtcNow },
                new Book { Id = Guid.NewGuid(), Title = "Domain-Driven Design", Author = "Eric Evans", Description = "Tackling complexity in the heart of software.", Isbn = "9780321125217", Price = 49.99m, Stock = 8, CreatedAtUtc = DateTime.UtcNow },
                new Book { Id = Guid.NewGuid(), Title = "The Pragmatic Programmer", Author = "Andrew Hunt", Description = "Your journey to mastery.", Isbn = "9780135957059", Price = 39.99m, Stock = 15, CreatedAtUtc = DateTime.UtcNow },
                new Book { Id = Guid.NewGuid(), Title = "Designing Data-Intensive Applications", Author = "Martin Kleppmann", Description = "The big ideas behind reliable systems.", Isbn = "9781449373320", Price = 44.99m, Stock = 10, CreatedAtUtc = DateTime.UtcNow }
            );
        }
        await db.SaveChangesAsync();
    }
}
