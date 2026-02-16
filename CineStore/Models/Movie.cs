namespace CineStore.Models;

public class Movie
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? ImageFile { get; set; }
    public DateOnly? ReleaseDate { get; set; }
    public Guid? GenreId { get; set; }
    public Genre? Genre { get; set; }
    public int? Stock  { get; set; }
    
    public List<Customer>? Customers { get; set; }
    public ICollection<Cart>? Carts { get; set; }
}