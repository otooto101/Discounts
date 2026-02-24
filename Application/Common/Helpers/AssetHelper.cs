namespace Application.Common.Helpers
{
    public static class AssetHelper
    {
        private static string _cdnUrl = "";
        private static string _defaultImage = "";

        public static void Initialize(string cdnUrl, string defaultImage)
        {
            var prefix = cdnUrl ?? "/uploads";
            if (!prefix.StartsWith("/")) prefix = "/" + prefix;

            _cdnUrl = prefix.TrimEnd('/');
            _defaultImage = defaultImage;
        }

        public static string GetImageUrl(string? fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return _defaultImage;

            var cleanFileName = fileName.TrimStart('/');

            var cleanCdn = _cdnUrl?.Trim('/') ?? string.Empty;

            if (string.IsNullOrWhiteSpace(cleanCdn))
            {
                return $"/{cleanFileName}";
            }

            return $"/{cleanCdn}/{cleanFileName}";
        }
    }
}