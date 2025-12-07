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
    public class BeautyHistoriesController : Controller
    {
        private readonly BeautyDbContext _context;

        public BeautyHistoriesController(BeautyDbContext context)
        {
            _context = context;
        }

        // GET: BeautyHistories
        public async Task<IActionResult> Index()
        {
            var beautyDbContext = _context.BeautyHistories.Include(b => b.Service).Include(b => b.Stylist).Include(b => b.User);
            return View(await beautyDbContext.ToListAsync());
        }

        // GET: BeautyHistories/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var beautyHistory = await _context.BeautyHistories
                .Include(b => b.Service)
                .Include(b => b.Stylist)
                .Include(b => b.User)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (beautyHistory == null)
            {
                return NotFound();
            }

            return View(beautyHistory);
        }
    }
}
