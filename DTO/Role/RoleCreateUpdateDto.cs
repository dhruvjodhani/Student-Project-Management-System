using System.ComponentModel.DataAnnotations;

namespace MyBackend.DTO.Role
{
    public class RoleCreateUpdateDto
    {
        [Required]
        [MaxLength(50)]
        public string RoleName { get; set; } = string.Empty;

        [MaxLength(250)]
        public string? Description { get; set; }
    }
}