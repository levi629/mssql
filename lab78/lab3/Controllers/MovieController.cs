using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using lab3.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace lab3.Controllers
{
    public class MovieController : Controller
    {
        private readonly AppDbContext _context;

        public MovieController(AppDbContext context)
        {
            _context = context;
        }

        // Fixed: async Index with filtering, sorting
        public async Task<IActionResult> Index(string searchQuery, int? genreId, int? minPoint, int? maxPoint, string sortOrder)
        {
            var movies = _context.Movies.Include(m => m.MovieCategory).AsQueryable();

            if (!string.IsNullOrEmpty(searchQuery))
                movies = movies.Where(m => m.Mname.Contains(searchQuery));

            if (genreId.HasValue)
                movies = movies.Where(m => m.Mid == genreId);

            if (minPoint.HasValue)
                movies = movies.Where(m => m.Mpoint >= minPoint.Value);

            if (maxPoint.HasValue)
                movies = movies.Where(m => m.Mpoint <= maxPoint.Value);

            // Sorting
            switch (sortOrder?.ToLower())
            {
                case "asc":
                    movies = movies.OrderBy(m => m.Mpoint);
                    break;
                case "desc":
                    movies = movies.OrderByDescending(m => m.Mpoint);
                    break;
                case "name_asc":
                    movies = movies.OrderBy(m => m.Mname);
                    break;
                case "name_desc":
                    movies = movies.OrderByDescending(m => m.Mname);
                    break;
            }

            ViewBag.SearchQuery = searchQuery;
            ViewBag.SelectedGenre = genreId;
            ViewBag.MinPoint = minPoint;
            ViewBag.MaxPoint = maxPoint;
            ViewBag.SortOrder = sortOrder;

            ViewBag.Genres = new SelectList(_context.MovieCategories, "CatId", "CatName");

            return View(await movies.ToListAsync());
        }


        public IActionResult Details(int id)
        {
            var movie = _context.Movies
                .Include(m => m.MovieCategory)
                .FirstOrDefault(m => m.Mid == id);
            if (movie == null)
            {
                return NotFound();
            }
            return View(movie);
        }

        public IActionResult Create()
        {
            var categories = _context.MovieCategories?.ToList() ?? new List<MovieCategory>();
            ViewBag.Genres = new SelectList(categories, "CatId", "CatName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Movie movie)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    _context.Movies.Add(movie);
                    _context.SaveChanges();
                    return RedirectToAction(nameof(Index));
                }
                var categories = _context.MovieCategories?.ToList() ?? new List<MovieCategory>();
                ViewBag.Genres = new SelectList(categories, "CatId", "CatName");

                return View(movie);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return View(movie);
            }
        }

        public IActionResult Edit(int id)
        {
            var movie = _context.Movies.FirstOrDefault(m => m.Mid == id);
            if (movie == null)
            {
                return NotFound();
            }

            ViewBag.Genres = new SelectList(_context.MovieCategories.ToList(), "CatId", "CatName", movie.CatId);
            return View(movie);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Movie movie)
        {
            if (id != movie.Mid)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var existingMovie = _context.Movies.FirstOrDefault(m => m.Mid == id);
                    if (existingMovie == null)
                    {
                        return NotFound();
                    }

                    existingMovie.Mname = movie.Mname;
                    existingMovie.Mpoint = movie.Mpoint;
                    existingMovie.CatId = movie.CatId;

                    _context.SaveChanges();
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Алдаа гарлаа: " + ex.Message);
                }
            }

            ViewBag.Genres = new SelectList(_context.MovieCategories.ToList(), "CatId", "CatName", movie.CatId);
            return View(movie);
        }

        public IActionResult Delete(int id)
        {
            var movie = _context.Movies.FirstOrDefault(m => m.Mid == id);
            if (movie == null)
            {
                return NotFound();
            }
            return View(movie);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            try
            {
                var movie = _context.Movies.FirstOrDefault(m => m.Mid == id);
                if (movie == null)
                {
                    return NotFound();
                }

                _context.Movies.Remove(movie);
                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                Console.WriteLine("Delete Error: " + ex.Message);
                return View();
            }
        }
    }
}


//public async Task<IActionResult> Rating(string searchQuery, int? genreId, string sortOrder)
//        {
           
//            var genres = await _context.MovieCategories
//                .Select(g => new SelectListItem
//                {
//                    Value = g.CatId.ToString(),
//                    Text = g.CatName,
//                    Selected = (genreId.HasValue && g.CatId == genreId) 
//                })
//                .ToListAsync();

            
//            var sortOptions = new List<SelectListItem>
//    {
//        new SelectListItem { Value = "", Text = "----", Selected = string.IsNullOrEmpty(sortOrder) },
//        new SelectListItem { Value = "asc", Text = "Өсөх", Selected = sortOrder == "asc" },
//        new SelectListItem { Value = "desc", Text = "Буурах", Selected = sortOrder == "desc" }
//    };

            
//            var movies = _context.Movies
//                .Include(m => m.MovieCategory)
//                .AsQueryable();

           
//            if (!string.IsNullOrWhiteSpace(searchQuery))
//            {
//                searchQuery = searchQuery.Trim();
//                movies = movies.Where(m => m.Mname.Contains(searchQuery));
//            }

//            if (genreId.HasValue && genreId.Value > 0)
//            {
//                movies = movies.Where(m => m.CatId == genreId);
//            }
//            switch (sortOrder?.ToLower())
//            {
//                case "asc":
//                    movies = movies.OrderBy(m => m.Mpoint);
//                    break;
//                case "desc":
//                    movies = movies.OrderByDescending(m => m.Mpoint);
//                    break;
//            }

//            ViewBag.SelectedGenre = genreId;
//            ViewBag.SearchQuery = searchQuery;
//            ViewBag.SortOrder = sortOrder;
//            ViewBag.Genres = genres;
//            ViewBag.SortOptions = sortOptions; 

//            return View(await movies.ToListAsync()); 
//        }


//    }
//}
