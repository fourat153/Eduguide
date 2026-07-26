using Eduguide.Infrastructure.Config;
using Eduguide.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddOptions<AppSettings>()
    .Bind(builder.Configuration.GetSection(AppSettings.SectionName))
    .ValidateDataAnnotations();

builder.Services.AddDbContext<EduguideDbContext>((sp, options) =>
{
    var appSettings = sp.GetRequiredService<IOptions<AppSettings>>().Value;
    options.UseNpgsql(appSettings.DatabaseUrl);
});

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        var appSettings = builder.Configuration.GetSection(AppSettings.SectionName).Get<AppSettings>()
            ?? new AppSettings();
        policy.WithOrigins(appSettings.CorsOriginsList)
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials();
    });
});

var app = builder.Build();

app.UseCors();

var appName = app.Configuration.GetSection(AppSettings.SectionName).Get<AppSettings>()?.AppName ?? "Eduguide";
var environment = app.Configuration.GetSection(AppSettings.SectionName).Get<AppSettings>()?.Environment ?? "development";

app.MapGet("/", () => new { app = appName, environment });

app.MapGet("/health", async (EduguideDbContext db) =>
{
    await db.Database.ExecuteSqlRawAsync("SELECT 1");
    return new { status = "ok", database = "connected" };
});

app.Run();
