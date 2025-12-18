using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PsiogNexus.TaskService.Models;

namespace PsiogNexus.TaskService
{
    [Route("api/[controller]")]
    [ApiController]
    public class WorkItemhistoriesController : ControllerBase
    {
        private readonly WorkItemDbContext _context;

        public WorkItemhistoriesController(WorkItemDbContext context)
        {
            _context = context;
        }

        // GET: api/WorkItemhistories
        [HttpGet]
        public async Task<ActionResult<IEnumerable<WorkItemhistory>>> GetTaskhistories()
        {
            return await _context.Taskhistories.ToListAsync();
        }

        // GET: api/WorkItemhistories/5
        [HttpGet("{id}")]
        public async Task<ActionResult<WorkItemhistory>> GetWorkItemhistory(int id)
        {
            var workItemhistory = await _context.Taskhistories.FindAsync(id);

            if (workItemhistory == null)
            {
                return NotFound();
            }

            return workItemhistory;
        }

        // PUT: api/WorkItemhistories/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutWorkItemhistory(int id, WorkItemhistory workItemhistory)
        {
            if (id != workItemhistory.HistoryId)
            {
                return BadRequest();
            }

            _context.Entry(workItemhistory).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!WorkItemhistoryExists(id))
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

        // POST: api/WorkItemhistories
        [HttpPost]
        public async Task<ActionResult<WorkItemhistory>> PostWorkItemhistory(WorkItemhistory workItemhistory)
        {
            _context.Taskhistories.Add(workItemhistory);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetWorkItemhistory", new { id = workItemhistory.HistoryId }, workItemhistory);
        }

        // DELETE: api/WorkItemhistories/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteWorkItemhistory(int id)
        {
            var workItemhistory = await _context.Taskhistories.FindAsync(id);
            if (workItemhistory == null)
            {
                return NotFound();
            }

            _context.Taskhistories.Remove(workItemhistory);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool WorkItemhistoryExists(int id)
        {
            return _context.Taskhistories.Any(e => e.HistoryId == id);
        }
    }
}
