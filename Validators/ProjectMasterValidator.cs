using FluentValidation;
using MyBackend.DTO.ProjectMaster;

namespace MyBackend.Validators
{
    public class ProjectMasterValidator : AbstractValidator<ProjectMasterCreateUpdateDto>
    {
        public ProjectMasterValidator()
        {
            RuleFor(x => x.ProjectTitle)
                .NotEmpty()
                .WithMessage("Project title is required")
                .MaximumLength(200)
                .WithMessage("Project title cannot exceed 200 characters");

            RuleFor(x => x.Description)
                .MaximumLength(500)
                .WithMessage("Description cannot exceed 500 characters")
                .When(x => !string.IsNullOrWhiteSpace(x.Description));
        }
    }
}