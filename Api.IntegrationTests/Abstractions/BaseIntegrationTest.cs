using Application.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Persistence;
using Respawn;
using Respawn.Graph;

namespace Api.IntegrationTests.Abstractions
{
    public abstract class BaseIntegrationTest : IClassFixture<WebApplicationFactory<Program>>, IAsyncLifetime
    {
        private readonly IServiceScope _scope;
        protected readonly HttpClient Client;
        protected readonly DiscountsDbContext DbContext;
        protected readonly AppIdentityDbContext IdentityContext;
        protected readonly IHashIdService HashIdService;

        protected BaseIntegrationTest(WebApplicationFactory<Program> factory)
        {
            var testFactory = factory.WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("Testing");

                builder.ConfigureAppConfiguration((context, config) =>
                {
                    var testDirectory = AppContext.BaseDirectory;
                    config.SetBasePath(testDirectory)
                          .AddJsonFile("appsettings.Testing.json", optional: false)
                          .AddEnvironmentVariables();
                });

                builder.ConfigureLogging(logging =>
                {
                    logging.ClearProviders();
                    logging.AddConsole();
                });

                builder.ConfigureServices(services =>
                {
                    var quartzService = services.FirstOrDefault(s =>
                        s.ImplementationType?.Name == "QuartzHostedService");
                    if (quartzService != null) services.Remove(quartzService);

                    services.Configure<Quartz.QuartzHostedServiceOptions>(options =>
                    {
                        options.WaitForJobsToComplete = false;
                    });
                });
            });

            Client = testFactory.CreateClient();
            _scope = testFactory.Services.CreateScope();

            DbContext = _scope.ServiceProvider.GetRequiredService<DiscountsDbContext>();
            IdentityContext = _scope.ServiceProvider.GetRequiredService<AppIdentityDbContext>();
            HashIdService = _scope.ServiceProvider.GetRequiredService<IHashIdService>();
        }

        public async Task InitializeAsync()
        {
            // 1. Reset the database (Wipes everything including roles)
            await SetupRespawner();

            // 2. RE-SEED THE ROLES immediately after the wipe
            using var scope = _scope.ServiceProvider.CreateScope();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            string[] roles = { "Admin", "Merchant", "Customer" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // 3. Ensure migrations are up to date (Optional but safe)
            await DbContext.Database.MigrateAsync();
            await IdentityContext.Database.MigrateAsync();
        }

        private async Task SetupRespawner()
        {
            var connection = DbContext.Database.GetDbConnection();
            await connection.OpenAsync();

            _respawner = await Respawner.CreateAsync(connection, new RespawnerOptions
            {
                TablesToIgnore = new Table[] { "__EFMigrationsHistory" },
                SchemasToInclude = new[] { "dbo", "identity" }
            });

            await _respawner.ResetAsync(connection);
        }

        private Respawner _respawner = default!;

        public Task DisposeAsync()
        {
            _scope.Dispose();
            return Task.CompletedTask;
        }
    }
}