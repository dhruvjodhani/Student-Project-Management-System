using Microsoft.AspNetCore.Http;

namespace MyBackend.DTO.User
{
    public class UserCreateUpdateDto
    {
        public int UserTypeId { get; set; }

        public int RoleId { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string? UserCode { get; set; }

        public string Email { get; set; } = string.Empty;

        public string DepartmentName { get; set; } = string.Empty;

        public int Semester { get; set; }

        public string Password { get; set; } = string.Empty;

        public string MobileNumber { get; set; } = string.Empty;

        public string? ProfilePicturePath { get; set; }

        public IFormFile? ProfilePicture { get; set; }

        public bool IsActive { get; set; } = true;

        public bool IsDeleted { get; set; } = false;
    }
}