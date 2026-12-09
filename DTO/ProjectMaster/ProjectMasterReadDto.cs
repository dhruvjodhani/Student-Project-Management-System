namespace MyBackend.DTO.ProjectMaster
{
    public class ProjectMasterReadDto
    {
        public int ProjectID { get; set; }

        public string ProjectTitle { get; set; } = string.Empty;

        public string? Description { get; set; }
    }
}