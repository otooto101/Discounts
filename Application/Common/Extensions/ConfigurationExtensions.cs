namespace Application.Common.Extensions;

using Application.Common.Models;
using Microsoft.Extensions.Configuration;

public static class ConfigurationExtensions
{
    public static ConnectionSettings GetAndValidateConnectionSettings(this IConfiguration configuration)
    {
        var settings = configuration.GetSection(ConnectionSettings.SectionName).Get<ConnectionSettings>();

        if (settings == null)
        {
            throw new InvalidOperationException($"Configuration section '{ConnectionSettings.SectionName}' is missing.");
        }

        if (string.IsNullOrWhiteSpace(settings.DiscountsDbConnection))
            throw new InvalidOperationException("SQL Connection String is missing.");

        if (string.IsNullOrWhiteSpace(settings.Redis))
            throw new InvalidOperationException("Redis Connection String is missing.");

        return settings;
    }
}