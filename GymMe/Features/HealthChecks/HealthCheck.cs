namespace GymMe.Features.HealthChecks;

public static class HealthChecks
{
    public static void CheckHealth(this IEndpointRouteBuilder app)
    {
        app.MapHealthChecks("/health/live", new HealthCheckOptions
        {
            Predicate = _ => false
        }).WithTags("Health Checks");

        app.MapHealthChecks("/health/ready", new HealthCheckOptions
        {
            Predicate = check => check.Tags.Contains("ready")
        }).WithTags("Health Checks");
    }
}

public static class HealthChecksEndpoint
{
    public static void MapHealthCheckEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/health/live", async (HealthCheckService healthCheckService) =>
        {
        var report = await healthCheckService.CheckHealthAsync(_ => false);
        return report.Status == HealthStatus.Healthy
             ? Results.Ok(new { status = report.Status.ToString() })
            : Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
        }).WithTags("Health");

        app.MapGet("/health/ready", async (HealthCheckService healthCheckService) =>
        {
             var report = await healthCheckService.CheckHealthAsync(check => check.Tags.Contains("ready"));
            return report.Status == HealthStatus.Healthy
                ? Results.Ok(new { status = report.Status.ToString() })
                : Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
        }).WithTags("Health");
    }
}
