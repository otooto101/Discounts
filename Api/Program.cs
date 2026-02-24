using Api.Extensions;
using Api.Mappings;
using Api.Middlewares.ExceptionHandlingMiddleware;
using API.Middlewares;
using Application;
using Application.Interfaces.Caches;
using Infrastructure;
using Infrastructure.Options;
using Persistence;
using Serilog;
using System.IdentityModel.Tokens.Jwt;

JwtSecurityTokenHandler.DefaultInboundClaimTypeMap.Clear();

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    Log.Information("Starting the Discounts API...");

    var builder = WebApplication.CreateBuilder(args);

    // --- SERILOG ---
    builder.Host.UseSerilog((context, services, configuration) => configuration
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext());

    // --- API CONFIGURATION ---
    builder.Services.AddApiServices();
    builder.Services.AddApiSwagger();
    builder.Services.AddApiHealthChecks(builder.Configuration);
    builder.Services.AddApiAuthentication(builder.Configuration);

    // --- ARCHITECTURAL LAYERS ---
    builder.Services.AddApplication();
    builder.Services.AddPersistence(builder.Configuration);
    builder.Services.AddInfrastructure(builder.Configuration);

    builder.Services.Configure<StorageOptions>(builder.Configuration.GetSection("Storage"));

    var app = builder.Build();

    ApiMappingConfig.Configure(app.Services);

    // --- MIDDLEWARE PIPELINE --- 
    app.UseMiddleware<ExceptionHandlingMiddleware>();

    if (app.Environment.IsDevelopment() || app.Environment.IsEnvironment("Test"))
    {
        app.UseMiddleware<RequestResponseLoggingMiddleware>();
    }

    app.UseSerilogRequestLogging();

    if (app.Environment.IsDevelopment())
    {
        app.UseDeveloperExceptionPage();

        var cache = app.Services.GetRequiredService<IGlobalSettingsCache>();
        await cache.InvalidateAsync();

        app.UseSwagger();
        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("/swagger/v1/swagger.json", "Discounts API v1");
            options.DisplayRequestDuration();
        });
    }

    app.UseHttpsRedirection();

    app.UseCustomStorage(builder.Configuration);

    app.UseRouting();

    app.UseAuthentication();
    app.UseAuthorization();

    app.MapControllers();
    app.MapApiHealthChecks();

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

public partial class Program { }