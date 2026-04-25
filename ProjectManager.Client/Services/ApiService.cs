using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using ProjectManager.Client.Models;

namespace ProjectManager.Client.Services
{
	public class ApiService
	{
		private readonly HttpClient _http = new() { BaseAddress = new Uri("https://localhost:7233/") };

		public async Task<List<Project>> GetProjectsAsync()
		{
			var response = await _http.GetAsync("api/projects");
			var json = await response.Content.ReadAsStringAsync();
			return JsonConvert.DeserializeObject<List<Project>>(json) ?? new List<Project>();
		}

		public async Task<Project> AddProjectAsync(Project project)
		{
			var json = JsonConvert.SerializeObject(project);
			var content = new StringContent(json, Encoding.UTF8, "application/json");
			var response = await _http.PostAsync("api/projects", content);
			var resultJson = await response.Content.ReadAsStringAsync();
			return JsonConvert.DeserializeObject<Project>(resultJson) ?? project;
		}

		public async Task DeleteProjectAsync(int id)
		{
			await _http.DeleteAsync($"api/projects/{id}");
		}

		public async Task<List<User>> GetUsersAsync()
		{
			var response = await _http.GetAsync("api/users");
			var json = await response.Content.ReadAsStringAsync();
			return JsonConvert.DeserializeObject<List<User>>(json) ?? new List<User>();
		}

		public async Task<User> AddUserAsync(User user)
		{
			var json = JsonConvert.SerializeObject(user);
			var content = new StringContent(json, Encoding.UTF8, "application/json");
			var response = await _http.PostAsync("api/users", content);
			var resultJson = await response.Content.ReadAsStringAsync();
			return JsonConvert.DeserializeObject<User>(resultJson) ?? user;
		}

		public async Task DeleteUserAsync(int id)
		{
			await _http.DeleteAsync($"api/users/{id}");
		}

		public async Task<List<ProjectTask>> GetTasksAsync()
		{
			var response = await _http.GetAsync("api/tasks");
			var json = await response.Content.ReadAsStringAsync();
			return JsonConvert.DeserializeObject<List<ProjectTask>>(json) ?? new List<ProjectTask>();
		}

		public async Task<ProjectTask> AddTaskAsync(ProjectTask task)
		{
			var json = JsonConvert.SerializeObject(task);
			var content = new StringContent(json, Encoding.UTF8, "application/json");
			var response = await _http.PostAsync("api/tasks", content);
			var resultJson = await response.Content.ReadAsStringAsync();
			return JsonConvert.DeserializeObject<ProjectTask>(resultJson) ?? task;
		}

		public async Task DeleteTaskAsync(int id)
		{
			await _http.DeleteAsync($"api/tasks/{id}");
		}
	}
}