using FluentValidation;
using MyBackend.DTO.Role;

namespace MyBackend.Validators
{
    public class RoleValidator : AbstractValidator<RoleCreateUpdateDto>
    {
        public RoleValidator()
        {
            RuleFor(x => x.RoleName)
                .NotEmpty()
                .WithMessage("Role name is required")
                .MaximumLength(50)
                .WithMessage("Role name cannot exceed 50 characters");

            RuleFor(x => x.Description)
                .MaximumLength(250)
                .WithMessage("Description cannot exceed 250 characters")
                .When(x => !string.IsNullOrWhiteSpace(x.Description));
        }
    }
}