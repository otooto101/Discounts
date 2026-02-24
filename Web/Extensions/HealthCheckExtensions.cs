using Application.Common.Extensions;
using Application.Common.Models; // Ensure this is referenced
using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;

namespace Web.Extensions
{
    public static class HealthCheckExtensions
    {
        public static IServiceCollection AddWebHealthChecks(this IServiceCollection services, IConfiguration configuration)
        {
            var settings = configuration.GetAndValidateConnectionSettings();

            services.AddHealthChecks()
                .AddSqlServer(
                    connectionString: settings.DiscountsDbConnection,
                    name: "SQL Server Database",
                    tags: new[] { "db", "sql" })
                .AddRedis(
                    redisConnectionString: settings.Redis,
                    name: "Redis Cache",
                    tags: new[] { "cache", "redis" });

            return services;
        }

        public static WebApplication MapWebHealthChecks(this WebApplication app)
        {
            app.MapHealthChecks("/health", new HealthCheckOptions
            {
                ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
            });

            return app;
        }
    }
}