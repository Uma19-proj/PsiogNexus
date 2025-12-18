using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PsiogNexus.UserService.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using MySqlConnector;

namespace PsiogNexus.UserService
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly UserDbContext _context;

        public UsersController(UserDbContext context)
        {
            _context = context;
        }
        // GET: api/Users
        [HttpGet]
        public async Task<ActionResult<IEnumerable<User>>> GetUsers()
        {
            return await _context.Users.ToListAsync();
        }

        // GET: api/Users/5
        [HttpGet("{id}")]
        public async Task<ActionResult<User>> GetUser(int id)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
            {
                return NotFound();
            }

            return user;
        }

        // PUT: api/Users/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutUser(int id, User user)
        {
            if (id != user.UserId)
            {
                return BadRequest();
            }

            _context.Entry(user).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!UserExists(id))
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

        [HttpPost]

        public async Task<ActionResult<User>> PostUser([FromBody] User user)

        {

            if (string.IsNullOrWhiteSpace(user.Email))

            {

                return BadRequest(new { message = "Email is required." });

            }

            var emailValidator = new EmailAddressAttribute();

            if (!emailValidator.IsValid(user.Email))

            {

                return BadRequest(new { message = "Email format is not valid." });

            }

            var emailExists = await _context.Users

                .AnyAsync(u => u.Email == user.Email);

            if (emailExists)

            {

                return Conflict(new { message = "Email already exists." });

            }

            _context.Users.Add(user);

            try

            {

                await _context.SaveChangesAsync();

            }

            catch (DbUpdateException ex)

            {

                if (ex.InnerException is MySqlException mysqlEx &&

                    mysqlEx.Number == 1062)

                {

                    return Conflict(new { message = "Email already exists." });

                }

                throw;

            }

            return CreatedAtAction("GetUser", new { id = user.UserId }, user);

        }



        // DELETE: api/Users/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool UserExists(int id)
        {
            return _context.Users.Any(e => e.UserId == id);
        }
    }
}
