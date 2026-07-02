using Microsoft.EntityFrameworkCore.Metadata.Internal;

using NDRCreates.Data;

namespace NDRCreates.Services.FileUploadService
{
    public interface IFileUploadService
    {
        Task<string> SaveFileAsync(IFormFile file, string subdirectory);
    }

    public class FileUploadService(IWebHostEnvironment _hostingEnvironment) : IFileUploadService
    {
        // Allowed file extensions for different types
        private static readonly Dictionary<string, string[]> _allowedExtensions = new()
        {
            { "packages", new[] { ".unitypackage" } },
            { "thumbnails", new[] { ".jpg", ".jpeg", ".png", ".gif" } }
        };

        public async Task<string> SaveFileAsync(IFormFile file, string subdirectory)
        {
            if (file == null || file.Length == 0)
            {
                throw new ArgumentException("File cannot be null or empty.", nameof(file));
            }

            // Get the allowed extensions for the given subdirectory
            if (!_allowedExtensions.TryGetValue(subdirectory.ToLowerInvariant(), out var extensions))
            {
                throw new ArgumentException($"Invalid subdirectory specified: {subdirectory}");
            }

            // Validate file extension
            var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!extensions.Contains(fileExtension))
            {
                throw new ArgumentException($"Invalid file type. Only {string.Join(", ", extensions)} are allowed in the '{subdirectory}' directory.");
            }

            // Define the server directory path
            var directoryPath = Path.Combine(_hostingEnvironment.WebRootPath, "Uploads/Files/", subdirectory);

            // Ensure the directory exists
            Directory.CreateDirectory(directoryPath);

            // Generate a unique filename using a GUID
            var uniqueFileName = Guid.NewGuid().ToString() + fileExtension;
            var filePath = Path.Combine(directoryPath, uniqueFileName);

            // Save the file to the server using a 'using' statement for resource management
            await using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            // Return the relative path to be stored in the database
            return Path.Combine("/Uploads/Files/", subdirectory, uniqueFileName).Replace("\\", "/");
        }
    }
}
