using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Api.Endpoints;

public static class HealthEndpoints
{
    public static void MapHealthEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/")
            .WithTags("Health")
            .AllowAnonymous();

        group.MapGet("/", () => Results.Redirect("/scalar/v1"))
        .WithName("Root")
        .ExcludeFromDescription();

        group.MapGet("/health/live", () => Results.Ok(new { status = "alive" }))
        .WithName("LivenessCheck")
        .WithSummary("Liveness probe")
        .WithDescription("Simple liveness check that confirms the API process is running");

        group.MapGet("/health/ready", async (HealthCheckService healthCheckService) =>
        {
            var report = await healthCheckService.CheckHealthAsync();
            var status = report.Status == HealthStatus.Healthy
                ? Results.Ok(new { status = "ready", checks = FormatReport(report) })
                : Results.Json(new { status = "not ready", checks = FormatReport(report) }, statusCode: 503);
            return status;
        })
        .WithName("ReadinessCheck")
        .WithSummary("Readiness probe")
        .WithDescription("Checks if the API and all dependencies (database, etc.) are ready to serve traffic");
    }

    private static object FormatReport(HealthReport report) =>
        report.Entries.Select(e => new
        {
            name = e.Key,
            status = e.Value.Status.ToString(),
            duration = e.Value.Duration.TotalMilliseconds + "ms",
            description = e.Value.Description
        });
}
