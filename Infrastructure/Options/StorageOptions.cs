namespace Infrastructure.Options
{
    public class StorageOptions
    {
        public string LocalPath { get; set; } = string.Empty;

        public string RequestPath { get; set; } = "/uploads";
        public string CdnUrl { get; set; } = string.Empty;

        public string DefaultImage { get; set; } = "/images/default-offer.jpg";
    }
}
