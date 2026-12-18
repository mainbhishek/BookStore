namespace BookStore.Domain.Entities;

public class BookReview
{
    public Guid Id { get; set; }
    public Guid BookId { get; set; }
    public Guid UserId { get; set; }
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }

    public Book Book { get; set; } = null!;
    public User User { get; set; } = null!;
}
