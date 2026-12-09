namespace MyBackend.DTO.UserRole
{
    public class UserRoleReadDto
    {
        public int UserId { get; set; }

        public string? FullName { get; set; }

        public int RoleId { get; set; }

        public string? RoleName { get; set; }
    }
}