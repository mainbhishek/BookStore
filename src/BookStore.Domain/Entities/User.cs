namespace BookStore.Domain.Entities;
public class User
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string Role { get; set; } = Roles.Customer;
    public DateTime CreatedAtUtc { get; set; }
}
public static class Roles
{
    public const string Customer = "Customer";
    public const string Admin = "Admin";
}