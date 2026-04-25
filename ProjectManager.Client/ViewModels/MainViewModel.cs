using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using ProjectManager.Client.Models;
using ProjectManager.Client.Services;

namespace ProjectManager.Client.ViewModels
{
	public class MainViewModel : BaseViewModel
	{
		private readonly ApiService _api = new();

		public ObservableCollection<Project> Projects { get; } = new();

		private Project? _selectedProject;
		public Project? SelectedProject
		{
			get => _selectedProject;
			set => Set(ref _selectedProject, value);
		}

		private string _newProjectName = "";
		public string NewProjectName
		{
			get => _newProjectName;
			set => Set(ref _newProjectName, value);
		}

		private string _newProjectDescription = "";
		public string NewProjectDescription
		{
			get => _newProjectDescription;
			set => Set(ref _newProjectDescription, value);
		}

		public ObservableCollection<User> Users { get; } = new();

		private User? _selectedUser;
		public User? SelectedUser
		{
			get => _selectedUser;
			set => Set(ref _selectedUser, value);
		}

		private string _newUserFullName = "";
		public string NewUserFullName
		{
			get => _newUserFullName;
			set => Set(ref _newUserFullName, value);
		}

		private string _newUserEmail = "";
		public string NewUserEmail
		{
			get => _newUserEmail;
			set => Set(ref _newUserEmail, value);
		}

		private string _newUserPosition = "";
		public string NewUserPosition
		{
			get => _newUserPosition;
			set => Set(ref _newUserPosition, value);
		}
		public ObservableCollection<ProjectTask> Tasks { get; } = new();

		private ProjectTask? _selectedTask;
		public ProjectTask? SelectedTask
		{
			get => _selectedTask;
			set => Set(ref _selectedTask, value);
		}

		private string _newTaskTitle = "";
		public string NewTaskTitle
		{
			get => _newTaskTitle;
			set => Set(ref _newTaskTitle, value);
		}

		private int _selectedProjectId;
		public int SelectedProjectId
		{
			get => _selectedProjectId;
			set => Set(ref _selectedProjectId, value);
		}

		public ICommand LoadProjectsCommand { get; }
		public ICommand AddProjectCommand { get; }
		public ICommand DeleteProjectCommand { get; }

		public ICommand LoadUsersCommand { get; }
		public ICommand AddUserCommand { get; }
		public ICommand DeleteUserCommand { get; }

		public ICommand LoadTasksCommand { get; }
		public ICommand AddTaskCommand { get; }
		public ICommand DeleteTaskCommand { get; }

		public MainViewModel()
		{

			LoadProjectsCommand = new RelayCommand(async _ => await LoadProjects());
			AddProjectCommand = new RelayCommand(async _ => await AddProject());
			DeleteProjectCommand = new RelayCommand(async _ => await DeleteProject(), _ => SelectedProject != null);


			LoadUsersCommand = new RelayCommand(async _ => await LoadUsers());
			AddUserCommand = new RelayCommand(async _ => await AddUser());
			DeleteUserCommand = new RelayCommand(async _ => await DeleteUser(), _ => SelectedUser != null);


			AddTaskCommand = new RelayCommand(async _ => await AddTask());
			DeleteTaskCommand = new RelayCommand(async _ => await DeleteTask(), _ => SelectedTask != null);

			LoadProjects();
			LoadUsers();
			LoadTasks();
		}
		private async Task LoadProjects()
		{
			var list = await _api.GetProjectsAsync();
			Projects.Clear();
			foreach (var p in list) Projects.Add(p);
		}

		private async Task AddProject()
		{
			if (string.IsNullOrWhiteSpace(NewProjectName))
			{
				MessageBox.Show("Введите название проекта!", "Ошибка",
					MessageBoxButton.OK, MessageBoxImage.Warning);
				return;
			}

			var newProject = new Project
			{
				Name = NewProjectName,
				Description = NewProjectDescription ?? "",
				StartDate = DateTime.Now,
				Status = "Active"
			};

			try
			{
				var created = await _api.AddProjectAsync(newProject);
				Projects.Add(created);
				NewProjectName = "";
				NewProjectDescription = "";
				MessageBox.Show("Проект добавлен!", "Успех",
					MessageBoxButton.OK, MessageBoxImage.Information);
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
					MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}

		private async Task DeleteProject()
		{
			if (SelectedProject != null)
			{
				var result = MessageBox.Show($"Удалить проект '{SelectedProject.Name}'?", "Подтверждение",
					MessageBoxButton.YesNo, MessageBoxImage.Question);

				if (result == MessageBoxResult.Yes)
				{
					await _api.DeleteProjectAsync(SelectedProject.Id);
					await LoadProjects();
				}
			}
		}
		private async Task LoadUsers()
		{
			var list = await _api.GetUsersAsync();
			Users.Clear();
			foreach (var u in list) Users.Add(u);
		}

		private async Task AddUser()
		{
			if (string.IsNullOrWhiteSpace(NewUserFullName))
			{
				MessageBox.Show("Введите ФИО пользователя!", "Ошибка",
					MessageBoxButton.OK, MessageBoxImage.Warning);
				return;
			}

			var newUser = new User
			{
				FullName = NewUserFullName,
				Email = string.IsNullOrWhiteSpace(NewUserEmail) ? "email@example.com" : NewUserEmail,
				Position = string.IsNullOrWhiteSpace(NewUserPosition) ? "Сотрудник" : NewUserPosition
			};

			try
			{
				var created = await _api.AddUserAsync(newUser);
				Users.Add(created);
				NewUserFullName = "";
				NewUserEmail = "";
				NewUserPosition = "";
				MessageBox.Show("Пользователь добавлен!", "Успех",
					MessageBoxButton.OK, MessageBoxImage.Information);
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
					MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}

		private async Task DeleteUser()
		{
			if (SelectedUser != null)
			{
				var result = MessageBox.Show($"Удалить пользователя '{SelectedUser.FullName}'?", "Подтверждение",
					MessageBoxButton.YesNo, MessageBoxImage.Question);

				if (result == MessageBoxResult.Yes)
				{
					await _api.DeleteUserAsync(SelectedUser.Id);
					await LoadUsers();
				}
			}
		}
		private async Task LoadTasks()
		{
			var list = await _api.GetTasksAsync();
			Tasks.Clear();
			foreach (var t in list) Tasks.Add(t);
		}

		private async Task AddTask()
		{
			if (string.IsNullOrWhiteSpace(NewTaskTitle))
			{
				MessageBox.Show("Введите название задачи!", "Ошибка",
					MessageBoxButton.OK, MessageBoxImage.Warning);
				return;
			}

			if (SelectedProjectId <= 0)
			{
				MessageBox.Show("Введите ID проекта!", "Ошибка",
					MessageBoxButton.OK, MessageBoxImage.Warning);
				return;
			}

			var newTask = new ProjectTask
			{
				Title = NewTaskTitle,
				Description = "Описание задачи",
				Priority = "Medium",
				Status = "ToDo",
				ProjectId = SelectedProjectId
			};

			try
			{
				var created = await _api.AddTaskAsync(newTask);
				Tasks.Add(created);
				NewTaskTitle = "";
				MessageBox.Show("Задача добавлена!", "Успех",
					MessageBoxButton.OK, MessageBoxImage.Information);
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
					MessageBoxButton.OK, MessageBoxImage.Error);
			}
		}

		private async Task DeleteTask()
		{
			if (SelectedTask != null)
			{
				var result = MessageBox.Show($"Удалить задачу '{SelectedTask.Title}'?", "Подтверждение",
					MessageBoxButton.YesNo, MessageBoxImage.Question);

				if (result == MessageBoxResult.Yes)
				{
					await _api.DeleteTaskAsync(SelectedTask.Id);
					await LoadTasks();
				}
			}
		}
	}
}