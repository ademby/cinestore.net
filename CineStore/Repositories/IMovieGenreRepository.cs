using CineStore.Models;

namespace CineStore.Repositories;

public interface IMovieGenreRepository
{
    Task<IEnumerable<Movie>> Get_Movies_ByGenre_InStock_Async(string genreName);
    Task<IEnumerable<Movie>> Get_Movies_OrderedByDateAndName_Async();
    Task<int> Get_CountOf_Movies_Async();
    Task<IEnumerable<Movie>> Get_Movies_WithGenres_Async();
    Task<IEnumerable<(Genre genre, int count)>> GetTop3GenresAsync();
}