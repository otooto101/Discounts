using Application.Common.Extensions;
using Application.Common.Models;
using Application.Interfaces;
using Application.Interfaces.Caches;
using Infrastructure.Caching;
using Infrastructure.Configurations;
using Infrastructure.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;


namespace Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            var settings = configuration.GetAndValidateConnectionSettings();

            // Core Services
            services.AddScoped<IAuthService, AuthService>();
            services.AddTransient<IFileStorageService, LocalFileStorageService>();
            services.AddSingleton<IHashIdService, HashIdService>();
            services.AddScoped<ITokenService, TokenService>();
            services.AddScoped<IApiAuthService, ApiAuthService>();

            // Redis & Caching
            services.AddSingleton<IConnectionMultiplexer>(sp => ConnectionMultiplexer.Connect(settings!.Redis));
            services.AddScoped<IReservationCache, RedisReservationCache>();
            services.AddSingleton<IGlobalSettingsCache, RedisGlobalSettingsCache>();

            services.AddSingleton<IParallelTaskRunner, ParallelTaskRunner>();
            services.AddScoped<ITrafficLogService, TrafficLogService>();

            // Background Jobs
            services.AddQuartzJobs();

            return services;
        }
    }
}
