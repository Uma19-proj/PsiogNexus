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
    public class AipredictionsController : ControllerBase
    {
        private readonly AimlDbContext _context;

        public AipredictionsController(AimlDbContext context)
        {
            _context = context;
        }

        // GET: api/Aipredictions
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Aiprediction>>> GetAipredictions()
        {
            return await _context.Aipredictions.ToListAsync();
        }

        // GET: api/Aipredictions/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Aiprediction>> GetAiprediction(int id)
        {
            var aiprediction = await _context.Aipredictions.FindAsync(id);

            if (aiprediction == null)
            {
                return NotFound();
            }

            return aiprediction;
        }

        // PUT: api/Aipredictions/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutAiprediction(int id, Aiprediction aiprediction)
        {
            if (id != aiprediction.PredictionId)
            {
                return BadRequest();
            }

            _context.Entry(aiprediction).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AipredictionExists(id))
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

        // POST: api/Aipredictions
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Aiprediction>> PostAiprediction(Aiprediction aiprediction)
        {
            _context.Aipredictions.Add(aiprediction);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetAiprediction", new { id = aiprediction.PredictionId }, aiprediction);
        }

        // DELETE: api/Aipredictions/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAiprediction(int id)
        {
            var aiprediction = await _context.Aipredictions.FindAsync(id);
            if (aiprediction == null)
            {
                return NotFound();
            }

            _context.Aipredictions.Remove(aiprediction);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool AipredictionExists(int id)
        {
            return _context.Aipredictions.Any(e => e.PredictionId == id);
        }
    }
}
