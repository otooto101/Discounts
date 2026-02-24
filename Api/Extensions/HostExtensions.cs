using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Persistence;
using Persistence.Identity;

namespace Api.Extensions
{
    public static class HostExtensions
    {
        public static async Task SeedDatabaseAsync(this IHost host)
        {
            using var scope = host.Services.CreateScope();
            var services = scope.ServiceProvider;

            var logger = services.GetRequiredService<ILogger<Program>>();

            try
            {
                var discountsContext = services.GetRequiredService<DiscountsDbContext>();
                var identityContext = services.GetRequiredService<AppIdentityDbContext>();
                var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
                var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

                logger.LogInformation("Applying EF Core migrations...");
                await discountsContext.Database.MigrateAsync();
                await identityContext.Database.MigrateAsync();

                logger.LogInformation("Seeding default database records...");
                await DbInitializer.SeedAsync(discountsContext, roleManager, userManager);

                logger.LogInformation("Database migration and seeding completed successfully.");
            }
            catch (Exception ex)
            {
                logger.LogCritical(ex, "A critical error occurred during database migration or seeding.");
                throw;
            }
        }
    }
}
