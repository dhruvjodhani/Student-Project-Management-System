using FluentValidation;
using MyBackend.DTO.Task;

namespace MyBackend.Validators
{
    public class TaskValidator : AbstractValidator<TaskCreateUpdateDto>
    {
        public TaskValidator()
        {
            RuleFor(x => x.ProjectAllocationID)
                .GreaterThan(0)
                .WithMessage("Project allocation is required");

            RuleFor(x => x.TaskTitle)
                .NotEmpty()
                .WithMessage("Task title is required")
                .MaximumLength(200)
                .WithMessage("Task title cannot exceed 200 characters");

            RuleFor(x => x.TaskDescription)
                .MaximumLength(500)
                .WithMessage("Task description cannot exceed 500 characters")
                .When(x => !string.IsNullOrWhiteSpace(x.TaskDescription));

            RuleFor(x => x.TaskStatusID)
                .GreaterThan(0)
                .WithMessage("Task status is required");

            RuleFor(x => x.TaskPriorityID)
                .GreaterThan(0)
                .WithMessage("Task priority is required");

            RuleFor(x => x.AssignedScore)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Assigned score cannot be negative");

            RuleFor(x => x.EarnedScore)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Earned score cannot be negative")
                .When(x => x.EarnedScore.HasValue);

            RuleFor(x => x.EarnedScore)
                .LessThanOrEqualTo(x => x.AssignedScore)
                .WithMessage("Earned score cannot be greater than assigned score")
                .When(x => x.EarnedScore.HasValue);

            RuleFor(x => x.TaskDueDate)
                .GreaterThanOrEqualTo(x => x.TaskStartDate)
                .WithMessage("Task due date must be greater than or equal to task start date")
                .When(x => x.TaskStartDate.HasValue && x.TaskDueDate.HasValue);

            RuleFor(x => x.TaskCompletedDate)
                .GreaterThanOrEqualTo(x => x.TaskStartDate)
                .WithMessage("Task completed date must be greater than or equal to task start date")
                .When(x => x.TaskStartDate.HasValue && x.TaskCompletedDate.HasValue);

            RuleFor(x => x.TaskCompletedDate)
                .GreaterThanOrEqualTo(x => x.TaskDueDate)
                .WithMessage("Task completed date must be greater than or equal to task due date")
                .When(x => x.TaskDueDate.HasValue && x.TaskCompletedDate.HasValue);

            RuleFor(x => x.NextFollowUpDate)
                .GreaterThanOrEqualTo(x => x.TaskStartDate)
                .WithMessage("Next follow-up date must be greater than or equal to task start date")
                .When(x => x.TaskStartDate.HasValue && x.NextFollowUpDate.HasValue);

            RuleFor(x => x.FacultyRemarks)
                .MaximumLength(500)
                .WithMessage("Faculty remarks cannot exceed 500 characters")
                .When(x => !string.IsNullOrWhiteSpace(x.FacultyRemarks));

            RuleFor(x => x.StudentRemarks)
                .MaximumLength(500)
                .WithMessage("Student remarks cannot exceed 500 characters")
                .When(x => !string.IsNullOrWhiteSpace(x.StudentRemarks));
        }
    }
}