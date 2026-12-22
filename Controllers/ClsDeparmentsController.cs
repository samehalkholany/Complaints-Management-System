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
    public class ClsDeparmentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ClsDeparmentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: ClsDeparments
        public async Task<IActionResult> Index()
        {
            var bookstoreDbContext = _context.clsDeparments.Include(c => c.ClsCollege);
            return View(await bookstoreDbContext.ToListAsync());
        }

        // GET: ClsDeparments/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var clsDeparment = await _context.clsDeparments
                .Include(c => c.ClsCollege)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (clsDeparment == null)
            {
                return NotFound();
            }

            return View(clsDeparment);
        }

        // GET: ClsDeparments/Create
        public IActionResult Create()
        {
            ViewData["ClsCollegeId"] = new SelectList(_context.clsColleges, "Id", "Name");
            return View();
        }

        // POST: ClsDeparments/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ClsCollegeId,Id,Name")] ClsDeparment clsDeparment)
        {
            if (ModelState.IsValid)
            {
                _context.Add(clsDeparment);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ClsCollegeId"] = new SelectList(_context.clsColleges, "Id", "Id", clsDeparment.ClsCollegeId);
            return View(clsDeparment);
        }

        // GET: ClsDeparments/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var clsDeparment = await _context.clsDeparments.FindAsync(id);
            if (clsDeparment == null)
            {
                return NotFound();
            }
            ViewData["ClsCollegeId"] = new SelectList(_context.clsColleges, "Id", "Id", clsDeparment.ClsCollegeId);
            return View(clsDeparment);
        }

        // POST: ClsDeparments/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ClsCollegeId,Id,Name")] ClsDeparment clsDeparment)
        {
            if (id != clsDeparment.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(clsDeparment);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ClsDeparmentExists(clsDeparment.Id))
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
            ViewData["ClsCollegeId"] = new SelectList(_context.clsColleges, "Id", "Id", clsDeparment.ClsCollegeId);
            return View(clsDeparment);
        }

        // GET: ClsDeparments/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var clsDeparment = await _context.clsDeparments
                .Include(c => c.ClsCollege)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (clsDeparment == null)
            {
                return NotFound();
            }

            return View(clsDeparment);
        }

        // POST: ClsDeparments/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var clsDeparment = await _context.clsDeparments.FindAsync(id);
            _context.clsDeparments.Remove(clsDeparment);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ClsDeparmentExists(int id)
        {
            return _context.clsDeparments.Any(e => e.Id == id);
        }
    }
}
