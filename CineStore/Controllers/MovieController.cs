using CineStore.Data;
using CineStore.Models;
using CineStore.Services.ServiceContracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CineStore.Controllers;

public class MovieController(
    ApplicationDbContext context,
    IImageUploaderService imageUploaderService,
    IMovieService movieService)
    : Controller
{

    public async Task<IActionResult> Index(string sortOrder, int page = 1, int pageSize = 4)
    {
        ViewBag.IdSortParm = sortOrder == "id_asc" ? "id_desc" : "id_asc";
        ViewBag.NameSortParm = sortOrder == "name_asc" ? "name_desc" : "name_asc";

        ViewBag.CurrentSort = sortOrder;

        var brute = await context.Movies.Include(m => m.Genre)
            .ToListAsync();
        // tri
        var list = sortOrder switch
        {
            "id_desc" => brute.OrderByDescending(x => x.Id).ToList(),
            "id_asc" => brute.OrderBy(x => x.Id).ToList(),

            "name_desc" => brute.OrderByDescending(x => x.Name).ToList(),
            "name_asc" => brute.OrderBy(x => x.Name).ToList(),
            _ => brute.OrderBy(m => m.Name).ToList()
        };

        // pagination
        var totalItems = list.Count;
        var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
        var items = list.Skip((page - 1) * pageSize).Take(pageSize).ToList();

        ViewBag.CurrentPage = page;
        ViewBag.TotalPages = totalPages;
        ViewBag.PageSize = pageSize;

        return View(items);
    }
    
    public IActionResult Details(int id)
    {
        var movie = context.Movies
            .Include(m => m.Genre)
            .FirstOrDefault(m => m.Id == id);
        return View(movie);
    }

    public IActionResult Create()
    {
        ViewData["Genres"] = new SelectList(context.Genres, "Id", "Name");
        var mvm = new MovieViewModel();
        return View(mvm);
    }
    
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MovieViewModel model)
    {
        // // If you want the photo to be required, check it explicitly:
        if (model.Image == null || model.Image.Length == 0)
        {
            ModelState.AddModelError(nameof(model.Image), "Please upload an image.");
        }
        
        if (!ModelState.IsValid)
        {
            ViewBag.Genres = new SelectList(context.Genres, "Id", "Name", model.Movie.GenreId);
            return View(model);
        }
        // enregistrer image
        var fileName = await imageUploaderService.SaveImageAsync(model.Image!);
        
        // enregistrer movie
        var movie = new Movie
        {
            Name = model.Movie.Name,
            GenreId = model.Movie.GenreId,
            ImageFile = fileName,
            ReleaseDate = model.Movie.ReleaseDate,
            Stock = model.Movie.Stock
        };

        context.Movies.Add(movie);
        await context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
    
    public async Task<IActionResult> Edit(int id)
    {
        var movie = await context.Movies.FindAsync(id);
        if (movie == null) return NotFound();
        
        ViewData["Genres"] = new SelectList(context.Genres, "Id", "Name", movie.GenreId);
        var model = new MovieViewModel { Movie = movie };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MovieViewModel model)
    {
        if (id != model.Movie.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                var movieToUpdate = await context.Movies.FindAsync(id);
                if (movieToUpdate == null) return NotFound();

                movieToUpdate.Name = model.Movie.Name;
                movieToUpdate.GenreId = model.Movie.GenreId;
                movieToUpdate.ReleaseDate = model.Movie.ReleaseDate;
                movieToUpdate.Stock = model.Movie.Stock;

                if (model.Image != null && model.Image.Length > 0)
                {
                    movieToUpdate.ImageFile = await imageUploaderService.SaveImageAsync(model.Image!);
                }

                context.Update(movieToUpdate);
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException) // I actually don't know what is this, but it's said to be good.
            {
                if (!context.Movies.Any(e => e.Id == model.Movie.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        ViewData["Genres"] = new SelectList(context.Genres, "Id", "Name", model.Movie.GenreId);
        return View(model);
    }

    public async Task<IActionResult> Delete(int id)
    {
        var movie = await context.Movies.FindAsync(id);
        if (movie == null) return NotFound();
        return View(movie);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, Movie movie)
    {
        if (id != movie.Id) return NotFound();
        context.Remove(movie);
        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Activity1()
    {
        return View(await movieService.Get_HistoricalMovies_InStock_Async());
    }
    
    public async Task<IActionResult> Activity2()
    {
        return View(await movieService.Get_Movies_OrderedByDateAndName_Async());
    }
    
    public async Task<IActionResult> Activity3()
    {
        return View(await movieService.Get_CountOf_Movies_Async());
    }
    
    public async Task<IActionResult> Activity5()
    {
        return View(await movieService.Get_Movies_WithGenres_Async());
    }

}