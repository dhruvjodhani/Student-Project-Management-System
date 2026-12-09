using System.ComponentModel.DataAnnotations;

namespace MyBackend.DTO.ProjectMaster
{
    public class ProjectMasterCreateUpdateDto
    {
        [Required]
        [MaxLength(200)]
        public string ProjectTitle { get; set; } = string.Empty;

        public string? Description { get; set; }
    }
}