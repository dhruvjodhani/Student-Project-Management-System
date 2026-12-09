using FluentValidation;
using MyBackend.DTO.UserRole;

namespace MyBackend.Validators
{
    public class UserRoleValidator : AbstractValidator<UserRoleCreateUpdateDto>
    {
        public UserRoleValidator()
        {
            RuleFor(x => x.RoleId)
                .GreaterThan(0)
                .WithMessage("Role is required");

            RuleFor(x => x.UserId)
                .GreaterThan(0)
                .WithMessage("User is required");
        }
    }
}