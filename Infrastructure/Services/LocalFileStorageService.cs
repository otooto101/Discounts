using Application.Interfaces;
using Infrastructure.Options;
using Microsoft.Extensions.Options;

namespace Infrastructure.Services
{
    public class LocalFileStorageService : IFileStorageService
    {
        private readonly StorageOptions _options;

        public LocalFileStorageService(IOptions<StorageOptions> options)
        {
            _options = options.Value;
        }

        public async Task<string> SaveFileAsync(Stream fileStream, string originalFileName, string folderName, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(_options.LocalPath))
                throw new InvalidOperationException("Storage:LocalPath is not configured in appsettings.");

            // Prepare Physical Path
            var uploadsFolder = Path.Combine(_options.LocalPath, folderName);

            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            // Generate Unique Filename
            var extension = Path.GetExtension(originalFileName);
            var uniqueFileName = $"{DateTime.Now:yyyyMMddHHmmss}_{Guid.NewGuid()}{extension}";

            var fullFilePath = Path.Combine(uploadsFolder, uniqueFileName);

            // Save to Disk
            using (var destinationStream = new FileStream(fullFilePath, FileMode.Create))
            {
                await fileStream.CopyToAsync(destinationStream, ct);
            }

            // Return Virtual Path (Standardized with forward slashes for Web/DB)
            // Example Result: "offers/20260213_guid.jpg"
            return Path.Combine(folderName, uniqueFileName).Replace("\\", "/");
        }

        public void DeleteFile(string fileName, string folderName)
        {
            if (string.IsNullOrEmpty(fileName)) return;

            var relativePath = fileName.Replace("/", Path.DirectorySeparatorChar.ToString())
                                       .TrimStart(Path.DirectorySeparatorChar);

            string fullPath;

            if (relativePath.StartsWith(folderName))
            {
                fullPath = Path.Combine(_options.LocalPath, relativePath);
            }
            else
            {
                fullPath = Path.Combine(_options.LocalPath, folderName, relativePath);
            }

            // Prevent Directory Traversal Attacks
            // Resolve any "../" to get the absolute, final physical path
            fullPath = Path.GetFullPath(fullPath);

            string allowedRoot = Path.GetFullPath(_options.LocalPath);

            if (!fullPath.StartsWith(allowedRoot, StringComparison.OrdinalIgnoreCase))
            {
                // Someone tried to hack the path! Just ignore the delete request.
                return;
            }

            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
        }
    }
}