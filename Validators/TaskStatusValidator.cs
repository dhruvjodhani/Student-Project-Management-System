using FluentValidation;
using MyBackend.DTO.TaskStatus;

namespace MyBackend.Validators
{
    public class TaskStatusValidator : AbstractValidator<TaskStatusCreateUpdateDto>
    {
        public TaskStatusValidator()
        {
            RuleFor(x => x.TaskStatusName)
                .NotEmpty()
                .WithMessage("Task status name is required")
                .MaximumLength(20)
                .WithMessage("Task status name cannot exceed 20 characters");

            RuleFor(x => x.TaskStatusCssClass)
                .NotEmpty()
                .WithMessage("Task status CSS class is required")
                .MaximumLength(100)
                .WithMessage("Task status CSS class cannot exceed 100 characters");
        }
    }
}