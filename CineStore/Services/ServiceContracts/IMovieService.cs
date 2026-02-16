using CineStore.Models;

namespace CineStore.Services.ServiceContracts;

public interface IMovieService
{
    Task<IEnumerable<Movie>> Get_HistoricalMovies_InStock_Async();
    Task<IEnumerable<Movie>> Get_Movies_OrderedByDateAndName_Async();
    Task<int> Get_CountOf_Movies_Async();
    Task<IEnumerable<Movie>> Get_Movies_WithGenres_Async();
}