using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using workerbranch.Models;

namespace workerbranch.Controllers
{
    public class TWorkersController : Controller
    {
        private readonly CrudContext _context;

        public TWorkersController(CrudContext context)
        {
            _context = context;
        }

        // GET: TWorkers
        public async Task<IActionResult> Index()
        {
            var crudContext = _context.TWorkers.Include(t => t.BidNavigation);
            return View(await crudContext.ToListAsync());
        }

        // GET: TWorkers/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tWorker = await _context.TWorkers
                .Include(t => t.BidNavigation)
                .FirstOrDefaultAsync(m => m.Wid == id);
            if (tWorker == null)
            {
                return NotFound();
            }

            return View(tWorker);
        }

        // GET: TWorkers/Create
        public IActionResult Create()
        {
            ViewData["Bid"] = new SelectList(_context.TBranches, "Bid", "Bname");
            return View();
        }

        // POST: TWorkers/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Wid,Wname,Bid")] TWorker tWorker)
        {
            if (!ModelState.IsValid)
            {
                _context.Add(tWorker);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["Bid"] = new SelectList(_context.TBranches, "Bid", "Bid", tWorker.Bid);
            return View(tWorker);
        }

        // GET: TWorkers/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tWorker = await _context.TWorkers.FindAsync(id);
            if (tWorker == null)
            {
                return NotFound();
            }
            ViewData["Bid"] = new SelectList(_context.TBranches, "Bid", "Bname", tWorker.Bid);
            return View(tWorker);
        }

        // POST: TWorkers/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Wid,Wname,Bid")] TWorker tWorker)
        {
            if (id != tWorker.Wid)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                try
                {
                    _context.Update(tWorker);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TWorkerExists(tWorker.Wid))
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
            ViewData["Bid"] = new SelectList(_context.TBranches, "Bid", "Bid", tWorker.Bid);
            return View(tWorker);
        }

        // GET: TWorkers/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tWorker = await _context.TWorkers
                .Include(t => t.BidNavigation)
                .FirstOrDefaultAsync(m => m.Wid == id);
            if (tWorker == null)
            {
                return NotFound();
            }

            return View(tWorker);
        }

        // POST: TWorkers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tWorker = await _context.TWorkers.FindAsync(id);
            if (tWorker != null)
            {
                _context.TWorkers.Remove(tWorker);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TWorkerExists(int id)
        {
            return _context.TWorkers.Any(e => e.Wid == id);
        }
    }
}
