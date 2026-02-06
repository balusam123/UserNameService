using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserNameService.Data;
using UserNameService.DTOs;
using UserNameService.Helpers;
using UserNameService.Models;

namespace UserNameService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsernameController : ControllerBase
    {
        private readonly AppDbContext _db;

        public UsernameController(AppDbContext db)
        {
            _db = db;
        }

        // GET: api/username/validate?username=test123
        [HttpGet("validate")]
        public async Task<IActionResult> Validate(string username)
        {
            try
            {
                if (!UsernameValidator.IsValid(username))
                    return BadRequest("Invalid username format");

                bool exists = await _db.UserAccounts
                    .AnyAsync(x => x.Username == username);

                return Ok(new
                {
                    IsValid = !exists,
                    Message = exists ? "Username already taken" : "Username available"
                });
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Unable to fetch the username");
            }
            
        }

        // POST: api/username
        [HttpPost]
        public async Task<IActionResult> Register(RegisterUsernameRequest request)
        {
            try
            {
                if (!UsernameValidator.IsValid(request.Username))
                    return BadRequest("Invalid username format");

                // Remove old username if exists
                var existing = await _db.UserAccounts
                    .FirstOrDefaultAsync(x => x.AccountId == request.AccountId);

                if (existing != null)
                    _db.UserAccounts.Remove(existing);

                bool usernameExists = await _db.UserAccounts
                    .AnyAsync(x => x.Username == request.Username);

                if (usernameExists)
                    return Conflict("Username already taken");

                _db.UserAccounts.Add(new UserAccount
                {
                    AccountId = request.AccountId,
                    Username = request.Username,
                    CreatedAt = DateTime.UtcNow
                });

                await _db.SaveChangesAsync();
                return Ok("Username registered successfully");
            }
            catch (Exception)
            {
                // Log the exception as needed
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while registering the username");
            }
            
        }
    }
}
