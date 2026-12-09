using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyBackend.Models
{
    public class ProjectAllocation
    {
        [Key]
        public int ProjectAllocationID { get; set; }

        public int ProjectID { get; set; }

        public int StudentID { get; set; }

        public int FacultyID { get; set; }

        public DateTime AssignedDate { get; set; }

        public DateTime ProjectStartDate { get; set; }

        public DateTime ProjectEndDate { get; set; }

        public int TotalTasksGiven { get; set; }

        public int TotalCompletedTasks { get; set; }

        public decimal ProgressPercentage { get; set; }

        public string? OverAllGrade { get; set; }

        public ProjectMaster? Project { get; set; }

        public User? Student { get; set; }

        public User? Faculty { get; set; }

        public ICollection<Task> Tasks { get; set; } = new List<Task>();
    }
}