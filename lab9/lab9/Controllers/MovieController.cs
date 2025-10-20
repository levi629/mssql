using lab9.Models;
using Microsoft.AspNetCore.Mvc;

public class MoviesController : Controller
{
    private readonly ApplicationDbContext _context;

    public MoviesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Movies
    public async Task<IActionResult> Index()
    {
        var movies = await _context.GetAllMoviesAsync();
        return View(movies);
    }

    // GET: Movies/Create
    [HttpGet]  // Explicitly marking this as GET
    public async Task<IActionResult> Create()
    {
        var categories = await _context.GetAllCategoriesAsync();
        ViewBag.Categories = categories;
        return View();
    }

    // POST: Movies/Create
    [HttpPost]  // Explicitly marking this as POST
    [ValidateAntiForgeryToken]  // Ensure this attribute is present
    public async Task<IActionResult> Create(string movieName, int categoryId)
    {
        if (ModelState.IsValid)
        {
            // Call your CreateMovieAsync method or whatever your logic is
            await _context.CreateMovieAsync(movieName, categoryId);
            return RedirectToAction(nameof(Index));
        }
        return View();
    }


    // GET: Movies/Edit/5
    [HttpGet]  // Explicitly marking as GET for edit
    public async Task<IActionResult> Edit(int id)
    {
        var movie = await _context.GetMovieByIdAsync(id);
        if (movie == null)
        {
            return NotFound();
        }

        var categories = await _context.GetAllCategoriesAsync();
        ViewBag.Categories = categories;
        return View(movie);
    }

    // POST: Movies/Edit/5
    [HttpPost]  // Explicitly marking as POST for edit
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, string movieName, int categoryId)
    {
        await _context.UpdateMovieAsync(id, movieName, categoryId);
        return RedirectToAction(nameof(Index));
    }

    // GET: Movies/Delete/5
    [HttpGet]  // Explicitly marking as GET for delete
    public async Task<IActionResult> Delete(int id)
    {
        var movie = await _context.GetMovieByIdAsync(id);
        if (movie == null)
        {
            return NotFound();
        }

        return View(movie);
    }

    // POST: Movies/Delete/5
    [HttpPost, ActionName("Delete")]  // Explicitly marking as POST for delete
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _context.DeleteMovieAsync(id);
        return RedirectToAction(nameof(Index));
    }
}
