using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebApplication19.Models;

namespace WebApplication19.Controllers
{
    public class ClsLevelsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ClsLevelsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: ClsLevels
        public async Task<IActionResult> Index()
        {
            return View(await _context.clsLevels.ToListAsync());
        }

        // GET: ClsLevels/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var clsLevel = await _context.clsLevels
                .FirstOrDefaultAsync(m => m.Id == id);
            if (clsLevel == null)
            {
                return NotFound();
            }

            return View(clsLevel);
        }

        // GET: ClsLevels/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: ClsLevels/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name")] ClsLevel clsLevel)
        {
            if (ModelState.IsValid)
            {
                _context.Add(clsLevel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(clsLevel);
        }

        // GET: ClsLevels/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var clsLevel = await _context.clsLevels.FindAsync(id);
            if (clsLevel == null)
            {
                return NotFound();
            }
            return View(clsLevel);
        }

        // POST: ClsLevels/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name")] ClsLevel clsLevel)
        {
            if (id != clsLevel.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(clsLevel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ClsLevelExists(clsLevel.Id))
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
            return View(clsLevel);
        }

        // GET: ClsLevels/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var clsLevel = await _context.clsLevels
                .FirstOrDefaultAsync(m => m.Id == id);
            if (clsLevel == null)
            {
                return NotFound();
            }

            return View(clsLevel);
        }

        // POST: ClsLevels/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var clsLevel = await _context.clsLevels.FindAsync(id);
            _context.clsLevels.Remove(clsLevel);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ClsLevelExists(int id)
        {
            return _context.clsLevels.Any(e => e.Id == id);
        }
    }
}
