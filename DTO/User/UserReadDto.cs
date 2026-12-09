namespace MyBackend.DTO.User
{
    public class UserReadDto
    {
        public int UserId { get; set; }

        public int UserTypeId { get; set; }

        public int RoleId { get; set; }

        public string RoleName { get; set; } = string.Empty;

        public string FullName { get; set; } = string.Empty;

        public string? UserCode { get; set; }

        public string DepartmentName { get; set; } = string.Empty;

        public int Semester { get; set; }

        public string Email { get; set; } = string.Empty;

        public string MobileNumber { get; set; } = string.Empty;

        public string? ProfilePicturePath { get; set; }

        public bool IsActive { get; set; }

        public bool? IsDeleted { get; set; }
    }
}