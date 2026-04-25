using FluentValidation;
using ProjectManager.API.Models;

namespace ProjectManager.API.Validators
{
	public class UserValidator : AbstractValidator<User>
	{
		public UserValidator()
		{
			RuleFor(x => x.FullName)
				.NotEmpty().WithMessage("ФИО обязательно")
				.MinimumLength(2).WithMessage("ФИО минимум 2 символа")
				.MaximumLength(100).WithMessage("ФИО не более 100 символов");

			RuleFor(x => x.Email)
				.NotEmpty().WithMessage("Email обязателен")
				.EmailAddress().WithMessage("Некорректный формат email");

			RuleFor(x => x.Position)
				.MaximumLength(50).WithMessage("Должность не более 50 символов");
		}
	}
}