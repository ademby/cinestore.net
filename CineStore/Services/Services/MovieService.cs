using CineStore.Models;
using CineStore.Repositories;
using CineStore.Services.ServiceContracts;

namespace CineStore.Services.Services;

public class MovieService(IMovieGenreRepository movieGenreRepo) : IMovieService
{
    public async Task<IEnumerable<Movie>> Get_HistoricalMovies_InStock_Async()
    {
        return await movieGenreRepo.Get_Movies_ByGenre_InStock_Async("Historical");
    }

    public async Task<IEnumerable<Movie>> Get_Movies_OrderedByDateAndName_Async()
    {
        return await movieGenreRepo.Get_Movies_OrderedByDateAndName_Async();
    }

    public async Task<int> Get_CountOf_Movies_Async()
    {
        return await movieGenreRepo.Get_CountOf_Movies_Async();
    }

    public Task<IEnumerable<Movie>> Get_Movies_WithGenres_Async()
    {
        return movieGenreRepo.Get_Movies_WithGenres_Async();
    }
}