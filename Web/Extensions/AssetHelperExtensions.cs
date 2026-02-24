using Application.Common.Helpers;

namespace Web.Extensions
{
    public static class AssetHelperExtensions
    {
        public static IHost InitializeAssetHelper(this IHost app)
        {
            using var scope = app.Services.CreateScope();
            var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();

            var cdnUrl = config["Storage:CdnUrl"];
            var defaultImg = config["Storage:DefaultImage"];

            AssetHelper.Initialize(cdnUrl, defaultImg);

            return app;
        }
    }
}
