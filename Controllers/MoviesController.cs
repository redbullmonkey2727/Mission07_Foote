using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Mission07_Foote.Data;
using Mission07_Foote.Models;

namespace Mission07_Foote.Controllers;

/// <summary>
/// Handles all CRUD operations for movies in Joel's collection.
/// </summary>
public class MoviesController : Controller
{
    private readonly MovieDbContext _context;

    public MoviesController(MovieDbContext context)
    {
        _context = context;
    }

    // GET: /Movies  — list all movies in the collection
    public async Task<IActionResult> Index()
    {
        var movies = await _context.Movies
            .Include(m => m.Category)
            .OrderBy(m => m.Title)
            .ToListAsync();

        return View(movies);
    }

    // GET: /Movies/Add
    [HttpGet]
    public IActionResult Add()
    {
        PopulateCategoryDropdown();
        return View(new Movie());
    }

    // POST: /Movies/Add
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(Movie movie)
    {
        if (ModelState.IsValid)
        {
            _context.Movies.Add(movie);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // Validation failed — repopulate dropdown and redisplay form with errors
        PopulateCategoryDropdown();
        return View(movie);
    }

    // GET: /Movies/Edit/5
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var movie = await _context.Movies.FindAsync(id);
        if (movie == null)
        {
            return NotFound();
        }

        PopulateCategoryDropdown();
        return View(movie);
    }

    // POST: /Movies/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Movie movie)
    {
        if (id != movie.MovieId)
        {
            return BadRequest();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Movies.Update(movie);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                // Another user deleted the record between load and save
                if (!_context.Movies.Any(m => m.MovieId == id))
                {
                    return NotFound();
                }
                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        PopulateCategoryDropdown();
        return View(movie);
    }

    // GET: /Movies/Delete/5  — confirmation page
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var movie = await _context.Movies
            .Include(m => m.Category)
            .FirstOrDefaultAsync(m => m.MovieId == id);

        if (movie == null)
        {
            return NotFound();
        }

        return View(movie);
    }

    // POST: /Movies/Delete/5  — actually perform the delete
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var movie = await _context.Movies.FindAsync(id);
        if (movie != null)
        {
            _context.Movies.Remove(movie);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Helper: populates ViewBag.Categories for the Add/Edit dropdowns.
    /// </summary>
    private void PopulateCategoryDropdown()
    {
        ViewBag.Categories = new SelectList(
            _context.Categories.OrderBy(c => c.CategoryName),
            nameof(Category.CategoryId),
            nameof(Category.CategoryName));
    }
}
