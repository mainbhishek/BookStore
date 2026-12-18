namespace BookStore.Domain.Entities;
public class CartItem
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid BookId { get; set; }
    public int Quantity { get; set; }
    public User User { get; set; } = null!;
    public Book Book { get; set; } = null!;
}