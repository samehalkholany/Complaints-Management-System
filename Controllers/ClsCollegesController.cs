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
    public class ClsCollegesController :Controller
    {
        private readonly ApplicationDbContext _context;

        public ClsCollegesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: ClsColleges
        public async Task<IActionResult> Index()
        {
            return View(await _context.clsColleges.ToListAsync());
        }

        // GET: ClsColleges/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var clsCollege = await _context.clsColleges
                .FirstOrDefaultAsync(m => m.Id == id);
            if (clsCollege == null)
            {
                return NotFound();
            }

            return View(clsCollege);
        }

        // GET: ClsColleges/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: ClsColleges/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name")] ClsCollege clsCollege)
        {
            if (ModelState.IsValid)
            {
                _context.Add(clsCollege);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(clsCollege);
        }

        // GET: ClsColleges/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var clsCollege = await _context.clsColleges.FindAsync(id);
            if (clsCollege == null)
            {
                return NotFound();
            }
            return View(clsCollege);
        }

        // POST: ClsColleges/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name")] ClsCollege clsCollege)
        {
            if (id != clsCollege.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(clsCollege);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ClsCollegeExists(clsCollege.Id))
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
            return View(clsCollege);
        }

        // GET: ClsColleges/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var clsCollege = await _context.clsColleges
                .FirstOrDefaultAsync(m => m.Id == id);
            if (clsCollege == null)
            {
                return NotFound();
            }

            return View(clsCollege);
        }

        // POST: ClsColleges/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var clsCollege = await _context.clsColleges.FindAsync(id);
            _context.clsColleges.Remove(clsCollege);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ClsCollegeExists(int id)
        {
            return _context.clsColleges.Any(e => e.Id == id);
        }
    }
}
