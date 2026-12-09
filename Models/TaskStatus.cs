using System.ComponentModel.DataAnnotations;

namespace MyBackend.Models
{
    public class TaskStatus
    {
        [Key]
        public int TaskStatusID { get; set; }

        [Required]
        [MaxLength(20)]
        public string TaskStatusName { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string TaskStatusCssClass { get; set; } = string.Empty;

        public ICollection<Task> Tasks { get; set; } = new List<Task>();
    }
}

       
