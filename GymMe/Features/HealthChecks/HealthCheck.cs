namespace GymMe.Features.HealthChecks;

public sealed class DatabaseHealthChecks(AppDbContext db) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext healthCheckContext,
        CancellationToken ct = default)
    {
        var canConnect = await db.Database.CanConnectAsync(ct);

        return canConnect
            ? HealthCheckResult.Healthy()
            : HealthCheckResult.Unhealthy("Cannot connect to GymMe SQLite database.");
    }
}

public static class HealthEndpoints
{
    public static WebApplicationBuilder AddGymMeHealthChecks(this WebApplicationBuilder builder)
    {
        builder.Services.AddHealthChecks()
            .AddCheck<DatabaseHealthChecks>(
                name: "database",
                tags: ["ready"]);

        return builder;
    }

    public static WebApplication MapHealthEndpoints(this WebApplication app)
    {
        app.MapGet("/health/live", async (HealthCheckService healthCheckService) =>
        {
            var report = await healthCheckService.CheckHealthAsync(_ => false);

            return report.Status == HealthStatus.Healthy
                ? Results.Ok(new { status = report.Status.ToString() })
                : Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
        })
        .WithTags("Health");

        app.MapGet("/health/ready", async (HealthCheckService healthCheckService) =>
        {
            var report = await healthCheckService.CheckHealthAsync(
                check => check.Tags.Contains("ready"));

            return report.Status == HealthStatus.Healthy
                ? Results.Ok(new { status = report.Status.ToString() })
                : Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
        })
        .WithTags("Health");

        return app;
    }
}
