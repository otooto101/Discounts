using Application.Interfaces;
using Infrastructure.Options;
using Microsoft.Extensions.FileProviders;

namespace Web.Extensions
{
    public static class StorageExtensions
    {
        public static IApplicationBuilder UseCustomStorage(this IApplicationBuilder app, IConfiguration configuration)
        {
            var storageOptions = configuration.GetSection("Storage").Get<StorageOptions>();

            if (storageOptions == null || string.IsNullOrEmpty(storageOptions.LocalPath))
            {
                throw new InvalidOperationException("Storage configuration is missing or invalid in appsettings.json.");
            }

            if (!Directory.Exists(storageOptions.LocalPath))
            {
                Directory.CreateDirectory(storageOptions.LocalPath);
            }

            // This allows files in 'C:/DiscountsUploads' to be accessed via 'https://.../uploads'
            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(storageOptions.LocalPath),
                RequestPath = storageOptions.RequestPath
            });

            return app;
        }

        /// <summary>
        /// Extracts the stream from an IFormFile and passes it to the underlying storage service.
        /// </summary>
        public static async Task<string?> ProcessFileUploadAsync(
            this IFileStorageService storageService,
            IFormFile? file,
            string folderName,
            CancellationToken ct = default)
        {
            if (file == null || file.Length == 0)
                return null;

            using var stream = file.OpenReadStream();
            return await storageService.SaveFileAsync(stream, file.FileName, folderName, ct);
        }

        /// <summary>
        /// Handles the common update scenario: Uploads a new file (if provided) and deletes the old one.
        /// </summary>
        public static async Task<string?> ProcessFileReplacementAsync(
            this IFileStorageService storageService,
            IFormFile? newFile,
            string? oldFileName,
            string folderName,
            CancellationToken ct = default)
        {
            if (newFile == null || newFile.Length == 0)
                return null;

            var newlyUploadedFileName = await storageService.ProcessFileUploadAsync(newFile, folderName, ct);

            if (!string.IsNullOrEmpty(oldFileName))
            {
                storageService.DeleteFile(oldFileName, folderName);
            }

            return newlyUploadedFileName;
        }
    }
}