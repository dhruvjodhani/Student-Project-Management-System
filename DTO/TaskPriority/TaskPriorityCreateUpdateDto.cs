using System.ComponentModel.DataAnnotations;

namespace MyBackend.DTO.TaskPriority
{
    public class TaskPriorityCreateUpdateDto
    {
        [Required]
        [MaxLength(20)]
        public string TaskPriorityName { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string TaskPriorityCssClass { get; set; } = string.Empty;
    }
}