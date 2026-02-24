namespace Web.Extensions
{
    public static class FileExtensions
    {
        private static readonly string[] AllowedImageTypes =
        {
            "image/jpeg",
            "image/jpg",
            "image/png",
            "image/webp"
        };

        public static bool IsValidImage(this IFormFile? file)
        {
            if (file == null) return true;

            return AllowedImageTypes.Contains(file.ContentType.ToLower());
        }

        public static bool IsUnderSizeLimit(this IFormFile? file, int mbLimit = 2)
        {
            if (file == null) return true;

            return file.Length <= mbLimit * 1024 * 1024;
        }
    }
}
