using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PsiogNexus.ProjectService.Models;

namespace PsiogNexus.ProjectService
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectmembersController : ControllerBase
    {
        private readonly ProjectDbContext _context;

        public ProjectmembersController(ProjectDbContext context)
        {
            _context = context;
        }

        // GET: api/Projectmembers
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Projectmember>>> GetProjectmembers()
        {
            return await _context.Projectmembers.ToListAsync();
        }

        // GET: api/Projectmembers/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Projectmember>> GetProjectmember(int id)
        {
            var projectmember = await _context.Projectmembers.FindAsync(id);

            if (projectmember == null)
            {
                return NotFound();
            }

            return projectmember;
        }

        // PUT: api/Projectmembers/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutProjectmember(int id, Projectmember projectmember)
        {
            if (id != projectmember.ProjectMemberId)
            {
                return BadRequest();
            }

            _context.Entry(projectmember).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProjectmemberExists(id))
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

        // POST: api/Projectmembers
        [HttpPost]
        public async System.Threading.Tasks.Task<ActionResult<Projectmember>> PostProjectmember(Projectmember projectmember)
        {
            // Ignore navigation to avoid EF trying to insert duplicate Project
            projectmember.Project = null;

            _context.Projectmembers.Add(projectmember);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetProjectmember", new { id = projectmember.ProjectMemberId }, projectmember);
        }

        // DELETE: api/Projectmembers/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProjectmember(int id)
        {
            var projectmember = await _context.Projectmembers.FindAsync(id);
            if (projectmember == null)
            {
                return NotFound();
            }

            _context.Projectmembers.Remove(projectmember);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ProjectmemberExists(int id)
        {
            return _context.Projectmembers.Any(e => e.ProjectMemberId == id);
        }
    }
}
