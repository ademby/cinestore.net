namespace CineStore.Models;

public class Cart
{
    public Guid Id { get; set; }
    public string? UserId { get; set; }
    public ICollection<Movie>? Movies { get; set; }
}