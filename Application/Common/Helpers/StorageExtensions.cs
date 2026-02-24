using Application.Interfaces;
using System.Text.RegularExpressions;

namespace Application.Common.Helpers
{
    public static class StorageExtensions
    {
        /// <summary>
        /// Dedicated helper for fresh uploads (POST).
        /// </summary>
        public static async Task<string?> ProcessBase64UploadAsync(
            this IFileStorageService storageService,
            string? base64String,
            string folderName,
            CancellationToken ct = default)
        {
            return await storageService.ProcessBase64ReplacementAsync(base64String, null, folderName, ct);
        }

        /// <summary>
        /// Handles the Base64 image upload/replacement logic (PUT/POST).
        /// </summary>
        public static async Task<string?> ProcessBase64ReplacementAsync(
            this IFileStorageService storageService,
            string? base64String,
            string? oldFileName,
            string folderName,
            CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(base64String))
                return oldFileName;

            var base64Data = base64String;
            var extension = ".jpg";

            if (base64String.Contains(","))
            {
                var match = Regex.Match(base64String, @"data:image/(?<type>.+?);base64,");
                if (match.Success)
                {
                    extension = $".{match.Groups["type"].Value}";
                    base64Data = base64String.Split(',')[1];
                }
            }

            byte[] imageBytes;
            try
            {
                imageBytes = Convert.FromBase64String(base64Data);
            }
            catch (FormatException)
            {
                return oldFileName;
            }

            if (imageBytes.Length == 0) return oldFileName;

            using var stream = new MemoryStream(imageBytes);

            var newlyUploadedPath = await storageService.SaveFileAsync(
                stream,
                $"upload{extension}",
                folderName,
                ct);

            if (!string.IsNullOrEmpty(oldFileName) && !string.IsNullOrEmpty(newlyUploadedPath))
            {
                storageService.DeleteFile(oldFileName, folderName);
            }

            return newlyUploadedPath;
        }
    }
}
