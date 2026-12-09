using FluentValidation;
using MyBackend.DTO.User;

namespace MyBackend.Validators
{
    public class UserValidator : AbstractValidator<UserCreateUpdateDto>
    {
        private static readonly string[] AllowedExtensions =
        {
            ".jpg",
            ".jpeg",
            ".png",
            ".webp"
        };

        private static readonly string[] AllowedContentTypes =
        {
            "image/jpeg",
            "image/png",
            "image/webp"
        };

        private const long MaxProfilePictureBytes = 5 * 1024 * 1024;

        public UserValidator()
        {
            
            RuleFor(x => x.UserTypeId)
                .GreaterThan(0)
                .WithMessage("User Type is required");

            
            RuleFor(x => x.FullName)
                .NotEmpty()
                .WithMessage("Full name is required")
                .MaximumLength(150)
                .WithMessage("Full name cannot exceed 150 characters");

          
            RuleFor(x => x.UserCode)
                .NotEmpty()
                .WithMessage("User code is required")
                .Length(8)
                .WithMessage("User code must be exactly 8 digits")
                .Matches(@"^240[0-9]{5}$")
                .WithMessage("User code must be 8 digits and start with 240");

            RuleFor(x => x.RoleId)
                .GreaterThan(0)
                .WithMessage("Role is required");
            RuleFor(x => x.Email)
                .NotEmpty()
                .WithMessage("Email is required")
                .MaximumLength(150)
                .WithMessage("Email cannot exceed 150 characters")
                .EmailAddress()
                .WithMessage("Please enter a valid email address")
                .Must(email => email.EndsWith("@gmail.com",
                    StringComparison.OrdinalIgnoreCase))
                .WithMessage("Only Gmail addresses ending with @gmail.com are allowed");

            RuleFor(x => x.DepartmentName)
                .NotEmpty()
                .WithMessage("Department name is required");

           
            RuleFor(x => x.Semester)
                .InclusiveBetween(1, 8)
                .WithMessage("Semester must be between 1 and 8. Semester greater than 8 is not allowed");

        
            RuleFor(x => x.Password)
                .NotEmpty()
                .WithMessage("Password is required")
                .Length(4, 8)
                .WithMessage("Password must be between 4 and 8 characters");

          
            RuleFor(x => x.MobileNumber)
                .NotEmpty()
                .WithMessage("Mobile number is required")
                .Length(10)
                .WithMessage("Mobile number must be exactly 10 digits")
                .Matches(@"^[0-9]+$")
                .WithMessage("Mobile number must contain only digits");

          
            RuleFor(x => x.ProfilePicturePath)
                .MaximumLength(500)
                .WithMessage("Profile picture path cannot exceed 500 characters")
                .When(x => !string.IsNullOrWhiteSpace(x.ProfilePicturePath));

            RuleFor(x => x.ProfilePicture)
                .Must(file => file == null || file.Length > 0)
                .WithMessage("Profile picture file is empty")
                .Must(file => file == null || file.Length <= MaxProfilePictureBytes)
                .WithMessage("Profile picture size cannot exceed 5 MB")
                .Must(file =>
                {
                    if (file == null)
                        return true;

                    var extension = Path.GetExtension(Path.GetFileName(file.FileName));
                    return !string.IsNullOrWhiteSpace(extension) &&
                           AllowedExtensions.Contains(extension, StringComparer.OrdinalIgnoreCase);
                })
                .WithMessage("Only .jpg, .jpeg, .png and .webp files are allowed")
                .Must(file =>
                    file == null ||
                    (!string.IsNullOrWhiteSpace(file.ContentType) &&
                     AllowedContentTypes.Contains(file.ContentType, StringComparer.OrdinalIgnoreCase)))
                .WithMessage("Invalid profile picture content type");
        }
    }
}