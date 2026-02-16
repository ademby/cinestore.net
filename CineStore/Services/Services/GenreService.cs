using CineStore.Models;
using CineStore.Repositories;
using CineStore.Services.ServiceContracts;

namespace CineStore.Services.Services;

public class GenreService(IMovieGenreRepository movieGenreRepo) : IGenreService
{
    public async Task<IEnumerable<(Genre genre, int count)>> GetTop3GenresAsync()
    {
        return await movieGenreRepo.GetTop3GenresAsync();
    }
}