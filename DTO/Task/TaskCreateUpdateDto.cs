using System.ComponentModel.DataAnnotations;

namespace MyBackend.DTO.Task
{
    public class TaskCreateUpdateDto
    {
        [Required]
        public int ProjectAllocationID { get; set; }

        [Required]
        [MaxLength(200)]
        public string TaskTitle { get; set; } = string.Empty;

        public string? TaskDescription { get; set; }

        [Required]
        public int TaskStatusID { get; set; }

        [Required]
        public int TaskPriorityID { get; set; }

        [Required]
        public decimal AssignedScore { get; set; }

        public decimal? EarnedScore { get; set; }

        public DateTime? TaskStartDate { get; set; }

        public DateTime? TaskDueDate { get; set; }

        public DateTime? TaskCompletedDate { get; set; }

        public DateTime? NextFollowUpDate { get; set; }

        [MaxLength(500)]
        public string? FacultyRemarks { get; set; }

        [MaxLength(500)]
        public string? StudentRemarks { get; set; }
    }
}