using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebApplication19.Models;
using System.IO;
using System.Threading.Tasks;

namespace WebApplication19.Controllers
{
    public class ClsStudentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ClsStudentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: ClsStudents
        public async Task<IActionResult> Index()
        {
            var bookstoreDbContext = _context.clsStudents.Include(c => c.ClsDeparment).Include(c => c.ClsLevel);
            return View(await bookstoreDbContext.ToListAsync());
        }

        // GET: ClsStudents/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var clsStudent = await _context.clsStudents
                .Include(c => c.ClsDeparment)
                .Include(c => c.ClsLevel)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (clsStudent == null)
            {
                return NotFound();
            }

            return View(clsStudent);
        }

        // GET: ClsStudents/Create
        public IActionResult Create()
        {
            ViewData["ClsDeparmentId"] = new SelectList(_context.clsDeparments, "Id", "Name");
            ViewData["ClsLevelId"] = new SelectList(_context.clsLevels, "Id", "Name");
            return View();
        }

        // POST: ClsStudents/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Email,Password,ClsDeparmentId,ClsLevelId,Id,Name")] ClsStudent clsStudent)
        {
            if (ModelState.IsValid)
            {
                _context.Add(clsStudent);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ClsDeparmentId"] = new SelectList(_context.clsDeparments, "Id", "Name", clsStudent.ClsDeparmentId);
            ViewData["ClsLevelId"] = new SelectList(_context.clsLevels, "Id", "Name", clsStudent.ClsLevelId);
            return View(clsStudent);
        }

        // GET: ClsStudents/Edit/5
         public async Task<IActionResult> Edit(int? id)
         {
             if (id == null)
             {
                 return NotFound();
             }

             var clsStudent = await _context.clsStudents.FindAsync(id);
             if (clsStudent == null)
             {


                 return NotFound();
             }
             ViewData["ClsDeparmentId"] = new SelectList(_context.clsDeparments, "Id", "Name", clsStudent.ClsDeparmentId);
             ViewData["ClsLevelId"] = new SelectList(_context.clsLevels, "Id", "Nmae", clsStudent.ClsLevelId);
             return View("Create",clsStudent);
         }

         // POST: ClsStudents/Edit/5
         // To protect from overposting attacks, enable the specific properties you want to bind to.
         // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
         [HttpPost]
         [ValidateAntiForgeryToken]
         public async Task<IActionResult> Edit(int id, [Bind("Email,Password,ClsDeparmentId,ClsLevelId,Id,Name")] ClsStudent clsStudent)
         {
             if (id != clsStudent.Id)
             {
                 return NotFound();
             }

             if (ModelState.IsValid)
             {
                 try
                 {
                     _context.Update(clsStudent);
                     await _context.SaveChangesAsync();
                 }
                 catch (DbUpdateConcurrencyException)
                 {
                     if (!ClsStudentExists(clsStudent.Id))
                     {
                         return NotFound();
                     }
                     else
                     {
                         throw;
                     }
                 }
                _context.SaveChanges();
                 return RedirectToAction(nameof(Index));
             }
             ViewData["ClsDeparmentId"] = new SelectList(_context.clsDeparments, "Id", "Id", clsStudent.ClsDeparmentId);
             ViewData["ClsLevelId"] = new SelectList(_context.clsLevels, "Id", "Id", clsStudent.ClsLevelId);
             return View(clsStudent);
         }
       
        // GET: ClsStudents/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var clsStudent = await _context.clsStudents
                .Include(c => c.ClsDeparment)
                .Include(c => c.ClsLevel)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (clsStudent == null)
            {
                return NotFound();
            }

            return View(clsStudent);
        }
        

            // POST: ClsStudents/Delete/5
            [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var clsStudent = await _context.clsStudents.FindAsync(id);
            _context.clsStudents.Remove(clsStudent);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ClsStudentExists(int id)
        {
            return _context.clsStudents.Any(e => e.Id == id);
        }

    }
}
  

     
 
