using Api.Data;
using Api.Data.Seed;
using Api.Extensions;
using Api.Middleware;
using FluentValidation;
using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Serilog
builder.Host.UseSerilog((context, configuration) =>
{
    configuration
        .ReadFrom.Configuration(context.Configuration)
        .Enrich.FromLogContext()
        .Enrich.WithProperty("Application", "DotNet10API")
        .WriteTo.Console();
});

// Database
builder.Services.AddDatabase(builder.Configuration);

// Application Services
builder.Services.AddApplicationServices();

// Authentication
builder.Services.AddAuthenticationServices(builder.Configuration);

// Validation
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

// API Documentation (Scalar)
builder.Services.AddScalarDocumentation();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy => policy
        .AllowAnyOrigin()
        .AllowAnyMethod()
        .AllowAnyHeader());
});

// Health Checks
var connectionString = DatabaseExtensions.GetConnectionString(builder.Configuration);
builder.Services.AddHealthChecks()
    .AddNpgSql(connectionString, name: "database");

var app = builder.Build();

// Middleware Pipeline
app.UseMiddleware<ExceptionHandlerMiddleware>();
app.UseMiddleware<RequestLoggingMiddleware>();
app.UseMiddleware<RateLimitMiddleware>();

app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();

// Scalar API Documentation
app.UseScalarDocumentation();

// Endpoints
app.MapApiEndpoints();

// Health Checks
app.MapHealthChecks("/health", new HealthCheckOptions
{
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
}).AllowAnonymous();

// Apply migrations and seed data on startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
    await DataSeeder.SeedAsync(db);
}

Log.Information(".NET 9 API starting up...");
app.Run();

// Make Program accessible for integration tests
public partial class Program { }
