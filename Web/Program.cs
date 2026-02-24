using Application;
using Application.Interfaces.Caches;
using FormHelper;
using Infrastructure;
using Infrastructure.Options;
using Persistence;
using Serilog;
using System.Reflection;
using Web.Extensions;
using Web.Mappings;
using Web.Middlewares.ExceptionHandlingMiddleware;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    Log.Information("Starting the Discounts Web UI...");

    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog((context, services, configuration) => configuration
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext(),
        preserveStaticLogger: true);

    builder.Services.AddControllersWithViews().AddCustomFormHelper();

    builder.Services.AddWebAuthentication();
    builder.Services.AddWebHealthChecks(builder.Configuration);

    builder.Services.AddApplication();
    builder.Services.AddPersistence(builder.Configuration);
    builder.Services.AddInfrastructure(builder.Configuration);

    builder.Services.Configure<StorageOptions>(builder.Configuration.GetSection("Storage"));

    var app = builder.Build();

    // app configurationss!
    WebMappingConfig.Configure(app.Services);
    app.InitializeAssetHelper();

    // middlewares
    app.UseMiddleware<ExceptionHandlingMiddleware>();
    app.UseSerilogRequestLogging();

    if (app.Environment.IsDevelopment())
    {
   //     app.UseDeveloperExceptionPage();

        var cache = app.Services.GetRequiredService<IGlobalSettingsCache>();
        await cache.InvalidateAsync();
    }
    else
    {
        app.UseHsts();
    }

    app.UseHttpsRedirection();

    app.UseCustomStorage(builder.Configuration);
    app.UseFormHelper();

    app.UseRouting();

    app.UseAuthentication();
    app.UseAuthorization();

    app.MapControllerRoute(
        name: "areas",
        pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

    app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}");

    app.MapWebHealthChecks();

    Log.Information("Seeding Database...");
    await app.SeedDatabaseAsync();

    Log.Information("Application is running!");
    app.Run();
}
catch (Exception ex) when (ex is not HostAbortedException)
{
    Log.Fatal(ex, "The application failed to start correctly.");
}
finally
{
    Log.CloseAndFlush();
}