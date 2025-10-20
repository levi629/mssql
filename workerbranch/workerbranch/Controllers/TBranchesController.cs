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
    public class TBranchesController : Controller
    {
        private readonly CrudContext _context;

        public TBranchesController(CrudContext context)
        {
            _context = context;
        }

        // GET: TBranches
        public async Task<IActionResult> Index()
        {
            return View(await _context.TBranches.ToListAsync());
        }

        // GET: TBranches/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tBranch = await _context.TBranches
                .FirstOrDefaultAsync(m => m.Bid == id);
            if (tBranch == null)
            {
                return NotFound();
            }

            return View(tBranch);
        }

        // GET: TBranches/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: TBranches/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Bid,Bname")] TBranch tBranch)
        {
            if (ModelState.IsValid)
            {
                _context.Add(tBranch);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(tBranch);
        }

        // GET: TBranches/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tBranch = await _context.TBranches.FindAsync(id);
            if (tBranch == null)
            {
                return NotFound();
            }
            return View(tBranch);
        }

        // POST: TBranches/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Bid,Bname")] TBranch tBranch)
        {
            if (id != tBranch.Bid)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tBranch);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TBranchExists(tBranch.Bid))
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
            return View(tBranch);
        }

        // GET: TBranches/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tBranch = await _context.TBranches
                .FirstOrDefaultAsync(m => m.Bid == id);
            if (tBranch == null)
            {
                return NotFound();
            }

            return View(tBranch);
        }

        // POST: TBranches/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tBranch = await _context.TBranches.FindAsync(id);
            if (tBranch != null)
            {
                _context.TBranches.Remove(tBranch);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TBranchExists(int id)
        {
            return _context.TBranches.Any(e => e.Bid == id);
        }
    }
}
