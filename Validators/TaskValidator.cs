using FluentValidation;
using TaskModel = ProjectManager.API.Models.Task;

namespace ProjectManager.API.Validators
{
	public class TaskValidator : AbstractValidator<TaskModel>
	{
		public TaskValidator()
		{
			RuleFor(x => x.Title)
				.NotEmpty().WithMessage("Название задачи обязательно")
				.MinimumLength(3).WithMessage("Название минимум 3 символа")
				.MaximumLength(200).WithMessage("Название не более 200 символов");

			RuleFor(x => x.Priority)
				.Must(p => p == "Low" || p == "Medium" || p == "High")
				.WithMessage("Приоритет должен быть: Low, Medium или High");

			RuleFor(x => x.Status)
				.Must(s => s == "ToDo" || s == "InProgress" || s == "Done")
				.WithMessage("Статус должен быть: ToDo, InProgress или Done");

			RuleFor(x => x.ProjectId)
				.GreaterThan(0).WithMessage("ProjectId должен быть больше 0");
		}
	}
}