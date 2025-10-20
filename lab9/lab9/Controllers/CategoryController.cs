using lab9.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class CategoriesController : Controller
{
    private readonly ApplicationDbContext _context;

    public CategoriesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Categories
    public async Task<IActionResult> Index()
    {
        // Fetch all categories using stored procedure sp_GetAllCategories
        var categories = await _context.GetAllCategoriesAsync();
        return View(categories);
    }

    // GET: Categories/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Categories/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TCategory category)
    {
        if (ModelState.IsValid)
        {
            // Call the stored procedure to create a new category
            await _context.CreateCategoryAsync(category.Cname);
            return RedirectToAction(nameof(Index));
        }
        return View(category);
    }

    // GET: Categories/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        // Fetch category by ID using stored procedure sp_GetCategoryById
        var category = _context.TCategories
                               .FromSqlRaw("EXEC sp_GetCategoryById @Cid = {0}", id)
                               .AsEnumerable()
                               .FirstOrDefault();
        if (category == null)
        {
            return NotFound();
        }
        return View(category);
    }

    // POST: Categories/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, TCategory category)
    {
        if (id != category.Cid)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            // Call the stored procedure to update the category
            await _context.UpdateCategoryAsync(category.Cid, category.Cname);
            return RedirectToAction(nameof(Index));
        }
        return View(category);
    }

    // GET: Categories/Delete/5
    public async Task<IActionResult> Delete(int id)
    {
        // Use FromSqlRaw, execute, then use FirstOrDefault
        var category = _context.TCategories
                               .FromSqlRaw("EXEC sp_GetCategoryById @Cid = {0}", id)
                               .AsEnumerable()
                               .FirstOrDefault();

        if (category == null)
        {
            return NotFound();
        }

        return View(category);
    }

    // POST: Categories/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        // Call the stored procedure to delete the category
        await _context.DeleteCategoryAsync(id);
        return RedirectToAction(nameof(Index));
    }
}
