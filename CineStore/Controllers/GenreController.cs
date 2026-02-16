using CineStore.Data;
using CineStore.Models;
using CineStore.Services.ServiceContracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CineStore.Controllers;

public class GenreController(ApplicationDbContext context, IGenreService genreService) : Controller
{
    // GET: Genre
    public async Task<IActionResult> Index()
    {
        return View(await context.Genres.ToListAsync());
    }

    // GET: Genre/Details/5
    public async Task<IActionResult> Details(Guid? id)
    {
        if (id == null) return NotFound();

        var genre = await context.Genres
            .FirstOrDefaultAsync(m => m.Id == id);
        if (genre == null) return NotFound();

        return View(genre);
    }

    // GET: Genre/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Genre/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Name")] Genre genre)
    {
        if (ModelState.IsValid)
        {
            genre.Id = Guid.NewGuid();
            context.Add(genre);
            await context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        return View(genre);
    }

    // GET: Genre/Edit/5
    public async Task<IActionResult> Edit(Guid? id)
    {
        if (id == null) return NotFound();

        var genre = await context.Genres.FindAsync(id);
        if (genre == null) return NotFound();
        return View(genre);
    }

    // POST: Genre/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, [Bind("Id,Name")] Genre genre)
    {
        if (id != genre.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                context.Update(genre);
                await context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!GenreExists(genre.Id)) return NotFound();

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        return View(genre);
    }

    // GET: Genre/Delete/5
    public async Task<IActionResult> Delete(Guid? id)
    {
        if (id == null) return NotFound();

        var genre = await context.Genres
            .FirstOrDefaultAsync(m => m.Id == id);
        if (genre == null) return NotFound();

        return View(genre);
    }

    // POST: Genre/Delete/5
    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id)
    {
        var genre = await context.Genres.FindAsync(id);
        if (genre != null) context.Genres.Remove(genre);

        await context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool GenreExists(Guid id)
    {
        return context.Genres.Any(e => e.Id == id);
    }
    
    public async Task<IActionResult> Activity6()
    {
        return View(await genreService.GetTop3GenresAsync());
    }
}