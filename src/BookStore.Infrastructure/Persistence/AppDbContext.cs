using BookStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
namespace BookStore.Infrastructure.Persistence;
public sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}
    public DbSet<User> Users => Set<User>();
    public DbSet<Book> Books => Set<Book>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(e => {
            e.HasKey(x => x.Id); e.Property(x => x.Email).HasMaxLength(256).IsRequired();
            e.HasIndex(x => x.Email).IsUnique(); e.Property(x => x.PasswordHash).HasMaxLength(500).IsRequired();
            e.Property(x => x.DisplayName).HasMaxLength(100).IsRequired(); e.Property(x => x.Role).HasMaxLength(32).IsRequired();
        });
        modelBuilder.Entity<Book>(e => {
            e.HasKey(x => x.Id); e.Property(x => x.Title).HasMaxLength(200).IsRequired();
            e.Property(x => x.Author).HasMaxLength(150).IsRequired(); e.Property(x => x.Description).HasMaxLength(2000).IsRequired();
            e.Property(x => x.Isbn).HasMaxLength(32).IsRequired(); e.HasIndex(x => x.Isbn).IsUnique(); e.HasIndex(x => x.Title); e.HasIndex(x => x.Author);
            e.Property(x => x.Price).HasPrecision(18, 2);
        });
        modelBuilder.Entity<CartItem>(e => {
            e.HasKey(x => x.Id); e.HasIndex(x => new { x.UserId, x.BookId }).IsUnique();
            e.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Book).WithMany().HasForeignKey(x => x.BookId).OnDelete(DeleteBehavior.Restrict);
        });
        modelBuilder.Entity<Order>(e => {
            e.HasKey(x => x.Id); e.Property(x => x.TotalAmount).HasPrecision(18, 2);
            e.Property(x => x.Status).HasMaxLength(32).IsRequired(); e.HasIndex(x => x.UserId); e.HasIndex(x => x.Status);
            e.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
            e.HasMany(x => x.Items).WithOne(x => x.Order).HasForeignKey(x => x.OrderId).OnDelete(DeleteBehavior.Cascade);
        });
        modelBuilder.Entity<OrderItem>(e => {
            e.HasKey(x => x.Id); e.Property(x => x.Title).HasMaxLength(200).IsRequired();
            e.Property(x => x.UnitPrice).HasPrecision(18, 2); e.HasIndex(x => x.OrderId); e.HasIndex(x => x.BookId);
        });
    }
}