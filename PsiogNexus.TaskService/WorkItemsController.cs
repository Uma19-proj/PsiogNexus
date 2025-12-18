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
    public class WorkItemsController : ControllerBase
    {
        private readonly WorkItemDbContext _context;

        public WorkItemsController(WorkItemDbContext context)
        {
            _context = context;
        }

        // GET: api/WorkItems
        [HttpGet]
        public async System.Threading.Tasks.Task<ActionResult<IEnumerable<WorkItem>>> GetTasks()
        {
            return await _context.Tasks.ToListAsync();
        }

        // GET: api/WorkItems/5
        [HttpGet("{id}")]
        public async System.Threading.Tasks.Task<ActionResult<WorkItem>> GetWorkItem(int id)
        {
            var workItem = await _context.Tasks.FindAsync(id);

            if (workItem == null)
            {
                return NotFound();
            }

            return workItem;
        }

        // PUT: api/WorkItems/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async System.Threading.Tasks.Task<IActionResult> PutWorkItem(int id, WorkItem workItem)
        {
            if (id != workItem.TaskId)
            {
                return BadRequest();
            }

            _context.Entry(workItem).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!WorkItemExists(id))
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

        // POST: api/WorkItems
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async System.Threading.Tasks.Task<ActionResult<WorkItem>> PostWorkItem(WorkItem workItem)
        {
            _context.Tasks.Add(workItem);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetWorkItem", new { id = workItem.TaskId }, workItem);
        }

        // DELETE: api/WorkItems/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteWorkItem(int id)
        {
            var workItem = await _context.Tasks.FindAsync(id);
            if (workItem == null)
            {
                return NotFound();
            }

            _context.Tasks.Remove(workItem);
            await _context.SaveChangesAsync();

            return NoContent();
        }



        private bool WorkItemExists(int id)
        {
            return _context.Tasks.Any(e => e.TaskId == id);
        }
    }
}
