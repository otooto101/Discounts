using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;

namespace Api.Extensions
{
    public static class ApiHealthCheckExtensions
    {
        public static IServiceCollection AddApiHealthChecks(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddHealthChecks()
                .AddSqlServer(
                    connectionString: configuration.GetConnectionString("DiscountsDbConnection")!,
                    name: "SQL Server Database",
                    tags: new[] { "db", "sql" })
                .AddRedis(
                    redisConnectionString: configuration.GetConnectionString("Redis")!,
                    name: "Redis Cache",
                    tags: new[] { "cache", "redis" });

            return services;
        }

        public static WebApplication MapApiHealthChecks(this WebApplication app)
        {
            app.MapHealthChecks("/api/health", new HealthCheckOptions
            {
                ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
            });

            return app;
        }
    }
}
