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
    public class ClsComplaintsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ClsComplaintsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: ClsComplaints
        public async Task<IActionResult> Index()
        {
            var bookstoreDbContext = _context.clsComplaints.Include(c => c.ClsStudent);
            return View(await bookstoreDbContext.ToListAsync());
        }

        // GET: ClsComplaints/Search
        public async Task<IActionResult> Search(string term)
        {
            if (string.IsNullOrEmpty(term))
            {
                return RedirectToAction(nameof(Index));
            }
            var result = await _context.clsComplaints
                .Include(c => c.ClsStudent)
                .Where(c => (c.TitleComplaint != null && c.TitleComplaint.Contains(term)) ||
                            (c.DetlisComplaint != null && c.DetlisComplaint.Contains(term)) ||
                            (c.TypeComplaint != null && c.TypeComplaint.Contains(term)))
                .ToListAsync();
            return View("Index", result);
        }

        // GET: ClsComplaints/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var clsComplaint = await _context.clsComplaints
                .Include(c => c.ClsStudent)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (clsComplaint == null)
            {
                return NotFound();
            }

            return View(clsComplaint);
        }

        // GET: ClsComplaints/Create
        public IActionResult Create()
        {
            ViewData["ClsStudentId"] = new SelectList(_context.clsStudents, "Id", "Name");
            return View();
        }

        // POST: ClsComplaints/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,DateComplaint,TitleComplaint,DetlisComplaint,TypeComplaint,StiteComplaint,ImageUrl,ClsStudentId")] ClsComplaint clsComplaint)
        {
            if (ModelState.IsValid)
            {
                _context.Add(clsComplaint);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ClsStudentId"] = new SelectList(_context.clsStudents, "Id", "Name", clsComplaint.ClsStudentId);
            return View(clsComplaint);
        }

        // GET: ClsComplaints/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var clsComplaint = await _context.clsComplaints.FindAsync(id);
            if (clsComplaint == null)
            {
                return NotFound();
            }
            ViewData["ClsStudentId"] = new SelectList(_context.clsStudents, "Id", "Name", clsComplaint.ClsStudentId);
            return View(clsComplaint);
        }

        // POST: ClsComplaints/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,DateComplaint,TitleComplaint,DetlisComplaint,TypeComplaint,StiteComplaint,ImageUrl,ClsStudentId")] ClsComplaint clsComplaint)
        {
            if (id != clsComplaint.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(clsComplaint);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ClsComplaintExists(clsComplaint.Id))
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
            ViewData["ClsStudentId"] = new SelectList(_context.clsStudents, "Id", "Name", clsComplaint.ClsStudentId);
            return View(clsComplaint);
        }

        // GET: ClsComplaints/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var clsComplaint = await _context.clsComplaints
                .Include(c => c.ClsStudent)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (clsComplaint == null)
            {
                return NotFound();
            }

            return View(clsComplaint);
        }

        // POST: ClsComplaints/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var clsComplaint = await _context.clsComplaints.FindAsync(id);
            _context.clsComplaints.Remove(clsComplaint);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ClsComplaintExists(int id)
        {
            return _context.clsComplaints.Any(e => e.Id == id);
        }
    }
}
