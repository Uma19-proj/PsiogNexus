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
    public class AisprintriskanalysisController : ControllerBase
    {
        private readonly AimlDbContext _context;

        public AisprintriskanalysisController(AimlDbContext context)
        {
            _context = context;
        }

        // GET: api/Aisprintriskanalysis
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Aisprintriskanalysis>>> GetAisprintriskanalyses()
        {
            return await _context.Aisprintriskanalyses.ToListAsync();
        }

        // GET: api/Aisprintriskanalysis/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Aisprintriskanalysis>> GetAisprintriskanalysis(int id)
        {
            var aisprintriskanalysis = await _context.Aisprintriskanalyses.FindAsync(id);

            if (aisprintriskanalysis == null)
            {
                return NotFound();
            }

            return aisprintriskanalysis;
        }

        // PUT: api/Aisprintriskanalysis/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutAisprintriskanalysis(int id, Aisprintriskanalysis aisprintriskanalysis)
        {
            if (id != aisprintriskanalysis.AnalysisId)
            {
                return BadRequest();
            }

            _context.Entry(aisprintriskanalysis).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AisprintriskanalysisExists(id))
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

        // POST: api/Aisprintriskanalysis
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Aisprintriskanalysis>> PostAisprintriskanalysis(Aisprintriskanalysis aisprintriskanalysis)
        {
            _context.Aisprintriskanalyses.Add(aisprintriskanalysis);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetAisprintriskanalysis", new { id = aisprintriskanalysis.AnalysisId }, aisprintriskanalysis);
        }

        // DELETE: api/Aisprintriskanalysis/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAisprintriskanalysis(int id)
        {
            var aisprintriskanalysis = await _context.Aisprintriskanalyses.FindAsync(id);
            if (aisprintriskanalysis == null)
            {
                return NotFound();
            }

            _context.Aisprintriskanalyses.Remove(aisprintriskanalysis);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool AisprintriskanalysisExists(int id)
        {
            return _context.Aisprintriskanalyses.Any(e => e.AnalysisId == id);
        }
    }
}
