using System.ComponentModel.DataAnnotations;

namespace MyBackend.Models
{
    public class User
    {
        public int UserId { get; set; }

        public int UserTypeID { get; set; }

        public UserType UserType { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string? UserCode { get; set; }

        public string Email { get; set; } = string.Empty;

        public string DepartmentName { get; set; } = string.Empty;

        public int Semester { get; set; }

        public string Password { get; set; } = string.Empty;

        public string MobileNumber { get; set; } = string.Empty;

        public string? ProfilePicturePath { get; set; }

        public bool IsActive { get; set; }

        public bool IsDeleted { get; set; }

        public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();

        public ICollection<ProjectAllocation> StudentProjectAllocations { get; set; } = new List<ProjectAllocation>();

        public ICollection<ProjectAllocation> FacultyProjectAllocations { get; set; } = new List<ProjectAllocation>();
    }
}