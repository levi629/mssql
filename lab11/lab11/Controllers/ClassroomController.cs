using lab11.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace lab11.Controllers
{
    public class ClassroomController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ClassroomController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Classroom
        public async Task<IActionResult> Index()
        {
            // Classroom болон багшийн мэдээллийг ачаална
            var classrooms = await _context.TClassrooms
                .Include(c => c.TidNavigation)  // Teacher-ийн мэдээллийг ачаалах
                .ToListAsync();

            return View(classrooms);  // View-нд шилжүүлнэ
        }

        // GET: Classroom/Create
        [HttpGet]
        public IActionResult Create()
        {
            // Багшийн жагсаалтыг ViewBag-д хадгална
            var teachers = _context.TTeachers.ToList();
            ViewBag.Teachers = teachers;
            return View();
        }

        // POST: Classroom/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TClassroom classroom)
        {
            // Багшийн мэдээлэл болон анги нэмэх үйлдлийг хийж байна
            if (!ModelState.IsValid)
            {
                _context.TClassrooms.Add(classroom);  // Classroom нэмнэ
                await _context.SaveChangesAsync();  // Өөрчлөлтийг хадгална
                return RedirectToAction(nameof(Index));  // Classroom жагсаалтад буцаж очно
            }

            // Багшийн жагсаалтыг буцааж харагдуулна
            ViewBag.Teachers = _context.TTeachers.ToList();
            return View(classroom);  // Create хуудсыг буцаана
        }

        // GET: Classroom/Edit/{id}
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();  // ID байхгүй бол NotFound буцаах
            }

            var classroom = await _context.TClassrooms
                .FirstOrDefaultAsync(m => m.Cid == id);  // Classroom-ыг ID-ээр хайна

            if (classroom == null)
            {
                return NotFound();  // Classroom олдсонгүй бол NotFound буцаах
            }

            ViewBag.Teachers = _context.TTeachers.ToList();  // Багшийн жагсаалтыг харуулах
            return View(classroom);  // Classroom засах хуудас
        }

        // POST: Classroom/Edit/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Cid,Cname,Tid")] TClassroom classroom)
        {
            if (id != classroom.Cid)
            {
                return NotFound();  // ID тохирохгүй бол NotFound буцаах
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(classroom);  // Classroom-ийг шинэчилнэ
                    await _context.SaveChangesAsync();  // Өөрчлөлтийг хадгална
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ClassroomExists(classroom.Cid))
                    {
                        return NotFound();  // Classroom байхгүй бол NotFound буцаах
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));  // Classroom жагсаалтад буцаж очно
            }
            ViewBag.Teachers = _context.TTeachers.ToList();  // Багшийн жагсаалтыг харуулах
            return View(classroom);  // Edit хуудсыг буцаах
        }

        // GET: Classroom/Delete/{id}
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();  // ID байхгүй бол NotFound буцаах
            }

            var classroom = await _context.TClassrooms
                .Include(c => c.TidNavigation)
                .FirstOrDefaultAsync(m => m.Cid == id);  // Classroom-ыг ID-ээр хайна

            if (classroom == null)
            {
                return NotFound();  // Classroom олдсонгүй бол NotFound буцаах
            }

            return View(classroom);  // Classroom устгах хуудас
        }

        // POST: Classroom/Delete/{id}
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var classroom = await _context.TClassrooms.FindAsync(id);  // Classroom хайна
            _context.TClassrooms.Remove(classroom);  // Classroom устгана
            await _context.SaveChangesAsync();  // Өөрчлөлтийг хадгална
            return RedirectToAction(nameof(Index));  // Classroom жагсаалтад буцаж очно
        }

        // Classroom байгаа эсэхийг шалгах
        private bool ClassroomExists(int id)
        {
            return _context.TClassrooms.Any(e => e.Cid == id);
        }
    }
}
