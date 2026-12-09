using FluentValidation;
using MyBackend.DTO.ProjectAllocation;

namespace MyBackend.Validators
{
    public class ProjectAllocationValidator : AbstractValidator<ProjectAllocationCreateUpdateDto>
    {
        public ProjectAllocationValidator()
        {
            RuleFor(x => x.ProjectID)
                .GreaterThan(0)
                .WithMessage("Project is required");

            RuleFor(x => x.StudentID)
                .GreaterThan(0)
                .WithMessage("Student is required");

            RuleFor(x => x.FacultyID)
                .GreaterThan(0)
                .WithMessage("Faculty is required");

            RuleFor(x => x.ProjectStartDate)
                .NotEmpty()
                .WithMessage("Project start date is required");

            RuleFor(x => x.ProjectEndDate)
                .NotEmpty()
                .WithMessage("Project end date is required")
                .GreaterThanOrEqualTo(x => x.ProjectStartDate)
                .WithMessage("Project end date must be greater than or equal to project start date");

            RuleFor(x => x.OverAllGrade)
                .MaximumLength(1)
                .WithMessage("Overall grade cannot exceed 1 character")
                .Matches("^[ABCabc]$")
                .WithMessage("Overall grade must be A, B, or C")
                .When(x => !string.IsNullOrWhiteSpace(x.OverAllGrade));
        }
    }
}