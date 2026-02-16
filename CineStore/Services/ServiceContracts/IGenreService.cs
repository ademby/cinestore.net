using CineStore.Models;

namespace CineStore.Services.ServiceContracts;

public interface IGenreService
{
    Task<IEnumerable<(Genre genre, int count)>> GetTop3GenresAsync();
}