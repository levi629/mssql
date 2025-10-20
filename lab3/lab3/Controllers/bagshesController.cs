using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using lab3.Models;

namespace lab3.Controllers
{
    public class bagshesController : Controller
    {
        private readonly MyAppContext _context;

        public bagshesController(MyAppContext context)
        {
            _context = context;
        }

        // GET: bagshes
        public async Task<IActionResult> Index()
        {
            return View(await _context.bagsh_db.ToListAsync());
        }

        // GET: bagshes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bagsh = await _context.bagsh_db
                .FirstOrDefaultAsync(m => m.id == id);
            if (bagsh == null)
            {
                return NotFound();
            }

            return View(bagsh);
        }

        // GET: bagshes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: bagshes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("id,name,did")] bagsh bagsh)
        {
            if (ModelState.IsValid)
            {
                _context.Add(bagsh);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(bagsh);
        }

        // GET: bagshes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bagsh = await _context.bagsh_db.FindAsync(id);
            if (bagsh == null)
            {
                return NotFound();
            }
            return View(bagsh);
        }

        // POST: bagshes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("id,name,did")] bagsh bagsh)
        {
            if (id != bagsh.id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(bagsh);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!bagshExists(bagsh.id))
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
            return View(bagsh);
        }

        // GET: bagshes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bagsh = await _context.bagsh_db
                .FirstOrDefaultAsync(m => m.id == id);
            if (bagsh == null)
            {
                return NotFound();
            }

            return View(bagsh);
        }

        // POST: bagshes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var bagsh = await _context.bagsh_db.FindAsync(id);
            if (bagsh != null)
            {
                _context.bagsh_db.Remove(bagsh);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool bagshExists(int id)
        {
            return _context.bagsh_db.Any(e => e.id == id);
        }
    }
}
