using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PsiogNexus.AnalyticsService.Models;

namespace PsiogNexus.AnalyticsService
{
    [Route("api/[controller]")]
    [ApiController]
    public class AnalyticsController : ControllerBase
    {
        private readonly AnalyticsDbContext _context;

        public AnalyticsController(AnalyticsDbContext context)
        {
            _context = context;
        }

        // GET: api/Analytics
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Analytic>>> GetAnalytics()
        {
            return await _context.Analytics.ToListAsync();
        }

        // GET: api/Analytics/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Analytic>> GetAnalytic(int id)
        {
            var analytic = await _context.Analytics.FindAsync(id);

            if (analytic == null)
            {
                return NotFound();
            }

            return analytic;
        }

        // PUT: api/Analytics/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutAnalytic(int id, Analytic analytic)
        {
            if (id != analytic.AnalyticsId)
            {
                return BadRequest();
            }

            _context.Entry(analytic).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AnalyticExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/Analytics
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Analytic>> PostAnalytic(Analytic analytic)
        {
            _context.Analytics.Add(analytic);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetAnalytic", new { id = analytic.AnalyticsId }, analytic);
        }

        // DELETE: api/Analytics/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAnalytic(int id)
        {
            var analytic = await _context.Analytics.FindAsync(id);
            if (analytic == null)
            {
                return NotFound();
            }

            _context.Analytics.Remove(analytic);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool AnalyticExists(int id)
        {
            return _context.Analytics.Any(e => e.AnalyticsId == id);
        }
    }
}
