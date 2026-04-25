using System;

namespace ProjectManager.Client.Models
{
	public class ProjectTask 
	{
		public int Id { get; set; }
		public string Title { get; set; } = string.Empty;
		public string Description { get; set; } = string.Empty;
		public string Priority { get; set; } = "Medium";
		public string Status { get; set; } = "ToDo";
		public DateTime? DueDate { get; set; }
		public DateTime CreatedAt { get; set; }
		public int ProjectId { get; set; }
		public int? AssigneeId { get; set; }
	}
}