using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectManager.Client.Models
{
    public class User
    {
		public int Id { get; set; }
		public string FullName { get; set; } = string.Empty;
		public string Email { get; set; } = string.Empty;
		public string Position { get; set; } = string.Empty;
		public DateTime CreatedAt { get; set; } = DateTime.Now;
	}
}
