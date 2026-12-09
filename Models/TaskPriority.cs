using System.ComponentModel.DataAnnotations;

namespace MyBackend.Models
{
    public class TaskPriority
    {
        [Key]
        public int TaskPriorityID { get; set; }

        [Required]
        [MaxLength(20)]
        public string TaskPriorityName { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string TaskPriortyCssClass { get; set; } = string.Empty;

       public ICollection<Task> Tasks { get; set; } = new List<Task>();
    }
}
       
    
