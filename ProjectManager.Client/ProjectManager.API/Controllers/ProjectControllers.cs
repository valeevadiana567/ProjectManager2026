using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectManager.API.Data;
using ProjectManager.API.Models;

namespace ProjectManager.API.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class ProjectsController : ControllerBase
	{
		private readonly AppDbContext _context;

		public ProjectsController(AppDbContext context)
		{
			_context = context;
		}

		[HttpGet]
		public async Task<ActionResult<IEnumerable<object>>> GetProjects()
		{
			var projects = await _context.Projects.ToListAsync();

			var result = projects.Select(p => new {
				p.Id,
				p.Name,
				p.Description,
				p.StartDate,
				p.EndDate,
				p.Status,
				p.CreatedAt
			});

			return Ok(result);
		}

		[HttpGet("{id}")]
		public async Task<ActionResult<object>> GetProject(int id)
		{
			var project = await _context.Projects.FindAsync(id);

			if (project == null)
				return NotFound();

			var result = new
			{
				project.Id,
				project.Name,
				project.Description,
				project.StartDate,
				project.EndDate,
				project.Status,
				project.CreatedAt
			};

			return Ok(result);
		}

		[HttpPost]
		public async Task<ActionResult<Project>> CreateProject(Project project)
		{
			_context.Projects.Add(project);
			await _context.SaveChangesAsync();
			return CreatedAtAction(nameof(GetProject), new { id = project.Id }, project);
		}

		[HttpPut("{id}")]
		public async Task<IActionResult> UpdateProject(int id, Project project)
		{
			if (id != project.Id)
				return BadRequest();

			_context.Entry(project).State = EntityState.Modified;
			await _context.SaveChangesAsync();
			return NoContent();
		}

		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteProject(int id)
		{
			var project = await _context.Projects.FindAsync(id);
			if (project == null)
				return NotFound();

			_context.Projects.Remove(project);
			await _context.SaveChangesAsync();
			return NoContent();
		}
	}
}