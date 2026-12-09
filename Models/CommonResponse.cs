namespace MyBackend.Models
{
    public class CommonResponse<T>
    {
        public bool Success { get; set; }
        public T? Data { get; set; }
        public string? Err { get; set; }
    }
}