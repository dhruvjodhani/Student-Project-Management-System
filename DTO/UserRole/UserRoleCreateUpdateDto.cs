using System.ComponentModel.DataAnnotations;

namespace MyBackend.DTO.UserRole
{
    public class UserRoleCreateUpdateDto
    {
        [Required]
        public int RoleId { get; set; }

        [Required]
        public int UserId { get; set; }
    }
}