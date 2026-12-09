namespace MyBackend.DTO.Role
{
    public class RoleReadDto
    {
        public int RoleId { get; set; }

        public string RoleName { get; set; } = string.Empty;

        public string? Description { get; set; }
    }
}