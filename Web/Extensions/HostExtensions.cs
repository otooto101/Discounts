using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Persistence;
using Persistence.Identity;

namespace Web.Extensions
{
    public static class HostExtensions
    {
        public static async Task SeedDatabaseAsync(this IHost host)
        {
            using var scope = host.Services.CreateScope();
            var services = scope.ServiceProvider;

            try
            {
                var discountsContext = services.GetRequiredService<DiscountsDbContext>();
                var identityContext = services.GetRequiredService<AppIdentityDbContext>();
                var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
                var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

                await discountsContext.Database.MigrateAsync();
                await identityContext.Database.MigrateAsync();

                await DbInitializer.SeedAsync(discountsContext, roleManager, userManager);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred during database seeding: {ex.Message}");
                throw;
            }
        }
    }
}