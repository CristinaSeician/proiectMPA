using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using proiectMPA.Data;
using proiectMPA.Models;

namespace proiectMPA.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RecommendationAPIController : Controller
    {
        private readonly BeautyDbContext _context;

        public RecommendationAPIController(BeautyDbContext context)
        {
            _context = context;
        }

        // GET: api/RecommendationAPIApi
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BeautyHistory>>> GetAll()
        {
            var histories = await _context.BeautyHistories
                                          .Include(b => b.User)
                                          .Include(b => b.Service)
                                          .Include(b => b.Stylist)
                                          .AsNoTracking()
                                          .ToListAsync();

            return Ok(histories);
        }

        // DELETE: api/RecommendationAPIApi/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var history = await _context.BeautyHistories.FindAsync(id);
            if (history == null)
            {
                return NotFound();
            }

            _context.BeautyHistories.Remove(history);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
