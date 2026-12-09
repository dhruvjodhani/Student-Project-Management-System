namespace MyBackend.Services
{
    public class FileService : IFileService
    {
        private readonly string _webRootPath;
        private const string FilesBaseFolder = "Files";
        private const long MaxProfilePictureBytes = 5 * 1024 * 1024;

        private static readonly HashSet<string> AllowedExtensions = new(
            StringComparer.OrdinalIgnoreCase)
        {
            ".jpg",
            ".jpeg",
            ".png",
            ".webp"
        };

        private static readonly HashSet<string> AllowedContentTypes = new(
            StringComparer.OrdinalIgnoreCase)
        {
            "image/jpeg",
            "image/png",
            "image/webp"
        };

        public FileService(IWebHostEnvironment environment)
        {
            _webRootPath = environment.WebRootPath
                ?? Path.Combine(environment.ContentRootPath, "wwwroot");

            if (!Directory.Exists(_webRootPath))
            {
                Directory.CreateDirectory(_webRootPath);
            }
        }

        public async Task<string> UploadFileAsync(
            IFormFile file,
            string subFolder)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("File is empty.");

            if (file.Length > MaxProfilePictureBytes)
                throw new ArgumentException("File size cannot exceed 5 MB.");

            if (string.IsNullOrWhiteSpace(subFolder) ||
                subFolder.Contains("..", StringComparison.Ordinal) ||
                Path.IsPathRooted(subFolder))
            {
                throw new ArgumentException("Invalid upload folder.");
            }

            var originalFileName = Path.GetFileName(file.FileName);

            if (string.IsNullOrWhiteSpace(originalFileName))
                throw new ArgumentException("File name is invalid.");

            var extension = Path.GetExtension(originalFileName);

            if (string.IsNullOrWhiteSpace(extension) ||
                !AllowedExtensions.Contains(extension))
            {
                throw new ArgumentException(
                    "Only .jpg, .jpeg, .png and .webp files are allowed.");
            }

            if (string.IsNullOrWhiteSpace(file.ContentType) ||
                !AllowedContentTypes.Contains(file.ContentType))
            {
                throw new ArgumentException(
                    "Invalid file content type. Only JPEG, PNG and WebP images are allowed.");
            }

            string uploadFolderPath = Path.Combine(
                _webRootPath,
                FilesBaseFolder,
                subFolder);

            if (!Directory.Exists(uploadFolderPath))
            {
                Directory.CreateDirectory(uploadFolderPath);
            }

            string uniqueFileName =
                $"{Guid.NewGuid()}_{originalFileName}";

            string fullPhysicalPath =
                Path.Combine(uploadFolderPath, uniqueFileName);

            using (var stream = new FileStream(
                fullPhysicalPath,
                FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return Path.Combine(
                FilesBaseFolder,
                subFolder,
                uniqueFileName)
                .Replace("\\", "/");
        }

        public void DeleteFile(string? relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath))
                return;

            if (relativePath.Contains("..", StringComparison.Ordinal))
                return;

            string fullPath = Path.Combine(
                _webRootPath,
                relativePath.TrimStart('/', '\\'));

            if (File.Exists(fullPath))
            {
                try
                {
                    File.Delete(fullPath);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(
                        $"Error deleting file {fullPath}: {ex.Message}");
                }
            }
        }
    }
}
