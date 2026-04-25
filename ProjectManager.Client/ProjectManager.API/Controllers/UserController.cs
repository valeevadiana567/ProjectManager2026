using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectManager.API.Data;
using ProjectManager.API.Models;

namespace ProjectManager.API.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class UsersController : ControllerBase
	{
		private readonly AppDbContext _context;

		public UsersController(AppDbContext context)
		{
			_context = context;
		}

		[HttpGet]
		public async Task<ActionResult<IEnumerable<object>>> GetUsers()
		{
			var users = await _context.Users.ToListAsync();

			var result = users.Select(u => new {
				u.Id,
				u.FullName,
				u.Email,
				u.Position
			});

			return Ok(result);
		}

		[HttpGet("{id}")]
		public async Task<ActionResult<object>> GetUser(int id)
		{
			var user = await _context.Users.FindAsync(id);

			if (user == null)
				return NotFound();

			var result = new
			{
				user.Id,
				user.FullName,
				user.Email,
				user.Position
			};

			return Ok(result);
		}

		[HttpPost]
		public async Task<ActionResult<User>> CreateUser(User user)
		{
			_context.Users.Add(user);
			await _context.SaveChangesAsync();
			return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);
		}

		[HttpPut("{id}")]
		public async Task<IActionResult> UpdateUser(int id, User user)
		{
			if (id != user.Id)
				return BadRequest();

			_context.Entry(user).State = EntityState.Modified;
			await _context.SaveChangesAsync();
			return NoContent();
		}

		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteUser(int id)
		{
			var user = await _context.Users.FindAsync(id);
			if (user == null)
				return NotFound();

			_context.Users.Remove(user);
			await _context.SaveChangesAsync();
			return NoContent();
		}
	}
}