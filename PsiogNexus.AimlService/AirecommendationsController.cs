using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PsiogNexus.AimlService.Models;

namespace PsiogNexus.AimlService
{
    [Route("api/[controller]")]
    [ApiController]
    public class AirecommendationsController : ControllerBase
    {
        private readonly AimlDbContext _context;

        public AirecommendationsController(AimlDbContext context)
        {
            _context = context;
        }

        // GET: api/Airecommendations
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Airecommendation>>> GetAirecommendations()
        {
            return await _context.Airecommendations.ToListAsync();
        }

        // GET: api/Airecommendations/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Airecommendation>> GetAirecommendation(int id)
        {
            var airecommendation = await _context.Airecommendations.FindAsync(id);

            if (airecommendation == null)
            {
                return NotFound();
            }

            return airecommendation;
        }

        // PUT: api/Airecommendations/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutAirecommendation(int id, Airecommendation airecommendation)
        {
            if (id != airecommendation.RecommendationId)
            {
                return BadRequest();
            }

            _context.Entry(airecommendation).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AirecommendationExists(id))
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

        // POST: api/Airecommendations
        [HttpPost]
        public async Task<ActionResult<Airecommendation>> PostAirecommendation(Airecommendation airecommendation)
        {
            _context.Airecommendations.Add(airecommendation);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetAirecommendation", new { id = airecommendation.RecommendationId }, airecommendation);
        }

        // DELETE: api/Airecommendations/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAirecommendation(int id)
        {
            var airecommendation = await _context.Airecommendations.FindAsync(id);
            if (airecommendation == null)
            {
                return NotFound();
            }

            _context.Airecommendations.Remove(airecommendation);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool AirecommendationExists(int id)
        {
            return _context.Airecommendations.Any(e => e.RecommendationId == id);
        }
    }
}
