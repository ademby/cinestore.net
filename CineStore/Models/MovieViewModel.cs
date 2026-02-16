namespace CineStore.Models;

public class MovieViewModel
{
    public Movie Movie { get; set; } = new Movie();
    public IFormFile? Image { get; set; }
}