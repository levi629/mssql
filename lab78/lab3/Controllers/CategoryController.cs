using lab3.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace lab3.Controllers
{
    public class MovieCategoryController : Controller
    {
        private readonly AppDbContext _context;
        public MovieCategoryController(AppDbContext context)
        {
            _context = context;
        }

        // GET: MovieCategory/Index (Read action)
        public ActionResult Index()
        {
            var categories = _context.MovieCategories.ToList(); 
            return View(categories); 
        }

        // GET: MovieCategory/Create (View for creating a new category)
        public ActionResult Create()
        {
            return View();
        }

        // POST: MovieCategory/Create (Write action to create new category)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(MovieCategory movieCategory)
        {
            _context.MovieCategories.Add(movieCategory);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
           
        }

        // GET: MovieCategory/Edit/5 (View for editing a category)
        public ActionResult Edit(int id)
        {
            var category = _context.MovieCategories.FirstOrDefault(m => m.CatId == id); 
            if (category == null)
            {
                return NotFound();
            }
            return View(category);
        }

        // POST: MovieCategory/Edit/5 (Write action to update the category)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, MovieCategory movieCategory)
        {
            try
            {
                var existingCategory = _context.MovieCategories.Where(m => m.CatId == id).FirstOrDefault();
                existingCategory.CatName = movieCategory.CatName; 
                _context.SaveChanges(); 
                return RedirectToAction(nameof(Index)); 
            }
            catch (Exception)
            {
                return View(movieCategory); 
            }
        }

        // GET: MovieCategory/Delete/5 (View for deleting a category)
        public ActionResult Delete(int id)
        {
            var category = _context.MovieCategories.FirstOrDefault(m => m.CatId == id); 
            if (category == null)
            {
                return NotFound(); 
            }
            return View(category);
        }

        // POST: MovieCategory/Delete/5 (Write action to delete a category)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            try
            {
                var category = _context.MovieCategories.FirstOrDefault(m => m.CatId == id); 
                if (category != null)
                {
                    _context.MovieCategories.Remove(category);
                    _context.SaveChanges(); 
                }
                else
                {
                    return NotFound();
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception )
            {
                return View();
            }
        }


    }
}
