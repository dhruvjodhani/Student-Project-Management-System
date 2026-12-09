using FluentValidation;
using MyBackend.DTO.UserType;

namespace MyBackend.Validators
{
    public class UserTypeValidator : AbstractValidator<UserTypeCreateUpdateDto>
    {
        public UserTypeValidator()
        {
            RuleFor(x => x.UserTypeName)
                .NotEmpty()
                .WithMessage("User type name is required")
                .MaximumLength(50)
                .WithMessage("User type name cannot exceed 50 characters");

            RuleFor(x => x.Description)
                .MaximumLength(250)
                .WithMessage("Description cannot exceed 250 characters")
                .When(x => !string.IsNullOrWhiteSpace(x.Description));
        }
    }
}