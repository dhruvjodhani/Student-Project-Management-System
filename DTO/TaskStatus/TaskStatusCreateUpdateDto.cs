using System.ComponentModel.DataAnnotations;

namespace MyBackend.DTO.TaskStatus
{
    public class TaskStatusCreateUpdateDto
    {
        [Required]
        [MaxLength(20)]
        public string TaskStatusName { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string TaskStatusCssClass { get; set; } = string.Empty;
    }
}