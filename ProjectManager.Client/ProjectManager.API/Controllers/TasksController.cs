using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjectManager.API.Data;
using TaskModel = ProjectManager.API.Models.Task;

namespace ProjectManager.API.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class TasksController : ControllerBase
	{
		private readonly AppDbContext _context;

		public TasksController(AppDbContext context)
		{
			_context = context;
		}

		[HttpGet]
		public async Task<ActionResult<IEnumerable<object>>> GetTasks()
		{
			var tasks = await _context.Tasks.ToListAsync();

			var result = tasks.Select(t => new {
				t.Id,
				t.Title,
				t.Description,
				t.Priority,
				t.Status
			});

			return Ok(result);
		}

		[HttpGet("{id}")]
		public async Task<ActionResult<object>> GetTask(int id)
		{
			var task = await _context.Tasks.FindAsync(id);

			if (task == null)
				return NotFound();

			var result = new
			{
				task.Id,
				task.Title,
				task.Description,
				task.Priority,
				task.Status
			};

			return Ok(result);
		}

		[HttpPost]
		public async Task<ActionResult<TaskModel>> CreateTask(TaskModel task)
		{
			_context.Tasks.Add(task);
			await _context.SaveChangesAsync();
			return CreatedAtAction(nameof(GetTask), new { id = task.Id }, task);
		}

		[HttpPut("{id}")]
		public async Task<IActionResult> UpdateTask(int id, TaskModel task)
		{
			if (id != task.Id)
				return BadRequest();

			_context.Entry(task).State = EntityState.Modified;
			await _context.SaveChangesAsync();
			return NoContent();
		}

		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteTask(int id)
		{
			var task = await _context.Tasks.FindAsync(id);
			if (task == null)
				return NotFound();

			_context.Tasks.Remove(task);
			await _context.SaveChangesAsync();
			return NoContent();
		}
	}
}