using lab11.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


public class TeacherController : Controller
{
    private readonly ApplicationDbContext _context;

    public TeacherController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: /Teacher/Create
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    // POST: /Teacher/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TTeacher teacher)
    {
        if (ModelState.IsValid)
        {
            _context.TTeachers.Add(teacher);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(teacher);
    }

    // GET: /Teacher/Index
    public async Task<IActionResult> Index()
    {
        var teachers = await _context.TTeachers
            .Include(t => t.TClassrooms)
            .ToListAsync();

        return View(teachers);
    }
}
