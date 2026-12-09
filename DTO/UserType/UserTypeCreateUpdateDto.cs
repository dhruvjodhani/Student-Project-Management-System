using System.ComponentModel.DataAnnotations;

namespace MyBackend.DTO.UserType
{
    public class UserTypeCreateUpdateDto
    {
        [Required]
        [MaxLength(50)]
        public string UserTypeName { get; set; } = string.Empty;

        [MaxLength(250)]
        public string? Description { get; set; }
    }
}