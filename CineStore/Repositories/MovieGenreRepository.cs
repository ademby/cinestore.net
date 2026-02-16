using CineStore.Data;
using CineStore.Models;
using Microsoft.EntityFrameworkCore;

namespace CineStore.Repositories;

public class MovieGenreRepository(ApplicationDbContext context) : IMovieGenreRepository
{
    private readonly DbSet<Movie> _movies = context.Set<Movie>();
    private readonly DbSet<Genre> _genres = context.Set<Genre>();

    public async Task<IEnumerable<Movie>> Get_Movies_ByGenre_InStock_Async(string genreName)
    {
        return await (
            from movie in _movies
            join genre in _genres
                on movie.GenreId equals genre.Id
            where genre.Name == genreName
            where movie.Stock > 0
            select new Movie
            {
                Id = movie.Id,
                Name = movie.Name,
                GenreId = movie.GenreId,
                Stock = movie.Stock,
                ReleaseDate = movie.ReleaseDate,
                ImageFile = movie.ImageFile,
                Genre = genre
            }
        ).ToListAsync();
    }

    public async Task<IEnumerable<Movie>> Get_Movies_OrderedByDateAndName_Async()
    {
        return await (
            from movie in _movies
            orderby movie.ReleaseDate descending, movie.Name
            select movie
        ).ToListAsync();
    }

    public async Task<int> Get_CountOf_Movies_Async()
    {
        return await _movies.CountAsync();
    }

    public async Task<IEnumerable<Movie>> Get_Movies_WithGenres_Async()
    {
        return await (
            from movie in _movies
            join genre in _genres
                on movie.GenreId equals genre.Id
            select new Movie
            {
                Id = movie.Id,
                Name = movie.Name,
                GenreId = movie.GenreId,
                Stock = movie.Stock,
                ReleaseDate = movie.ReleaseDate,
                ImageFile = movie.ImageFile,
                Genre = genre
            }
        ).ToListAsync();
    }

    public async Task<IEnumerable<(Genre genre, int count)>> GetTop3GenresAsync()
    {
        return
        (
            await
                (
                    from genre in _genres
                    join movie in _movies on genre.Id equals movie.GenreId
                    group movie by genre
                    into genreGroup
                    where genreGroup.Any()
                    orderby genreGroup.Count() descending
                    select new { genre = genreGroup.Key, count = genreGroup.Count() }
                )
                .Take(3)
                .ToListAsync()
        ).Select(g => (g.genre, g.count));
    }
}