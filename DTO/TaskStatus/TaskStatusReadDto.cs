namespace MyBackend.DTO.TaskStatus
{
    public class TaskStatusReadDto
    {
        public int TaskStatusID { get; set; }

        public string TaskStatusName { get; set; } = string.Empty;

        public string TaskStatusCssClass { get; set; } = string.Empty;
    }
}