using System.ComponentModel.DataAnnotations;

namespace MyBackend.DTO.ProjectAllocation
{
    public class ProjectAllocationCreateUpdateDto
    {
        [Required]
        public int ProjectID { get; set; }

        [Required]
        public int StudentID { get; set; }

        [Required]
        public int FacultyID { get; set; }

        [Required]
        public DateTime ProjectStartDate { get; set; }

        [Required]
        public DateTime ProjectEndDate { get; set; }

        [MaxLength(1)]
        [RegularExpression("^[ABCabc]$",
            ErrorMessage = "Overall grade must be A, B, or C.")]
        public string? OverAllGrade { get; set; }
    }
}