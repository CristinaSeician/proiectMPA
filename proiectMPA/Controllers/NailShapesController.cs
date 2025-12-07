using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using proiectMPA.Data;
using proiectMPA.Models;

namespace proiectMPA.Controllers
{
    public class NailShapesController : Controller
    {
        private readonly BeautyDbContext _context;

        public NailShapesController(BeautyDbContext context)
        {
            _context = context;
        }

        // GET: NailShapes
        public async Task<IActionResult> Index()
        {
            return View(await _context.NailShapes.ToListAsync());
        }

        // GET: NailShapes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var nailShape = await _context.NailShapes
                .FirstOrDefaultAsync(m => m.Id == id);
            if (nailShape == null)
            {
                return NotFound();
            }

            return View(nailShape);
        }

        // GET: NailShapes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: NailShapes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name")] NailShape nailShape)
        {
            if (ModelState.IsValid)
            {
                _context.Add(nailShape);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(nailShape);
        }

        // GET: NailShapes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var nailShape = await _context.NailShapes.FindAsync(id);
            if (nailShape == null)
            {
                return NotFound();
            }
            return View(nailShape);
        }

        // POST: NailShapes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name")] NailShape nailShape)
        {
            if (id != nailShape.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(nailShape);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!NailShapeExists(nailShape.Id))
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
            return View(nailShape);
        }

        // GET: NailShapes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var nailShape = await _context.NailShapes
                .FirstOrDefaultAsync(m => m.Id == id);
            if (nailShape == null)
            {
                return NotFound();
            }

            return View(nailShape);
        }

        // POST: NailShapes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var nailShape = await _context.NailShapes.FindAsync(id);
            if (nailShape != null)
            {
                _context.NailShapes.Remove(nailShape);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool NailShapeExists(int id)
        {
            return _context.NailShapes.Any(e => e.Id == id);
        }
    }
}
