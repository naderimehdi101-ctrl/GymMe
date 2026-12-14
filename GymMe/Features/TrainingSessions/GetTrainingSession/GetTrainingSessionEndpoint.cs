namespace GymMe.Features.TrainingSessions.GetTrainingSession;

public static class GetTrainingSessionEndpoint
{
    public static void MapGetTrainingSessionEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/sessions/{id:int}", async (
            int id,
            ClaimsPrincipal user,
            GetTrainingSessionHandler handler,
            CancellationToken ct) =>
        {
            var userIdClaim = user.FindFirstValue(ClaimTypes.NameIdentifier);
            var role = user.FindFirstValue(ClaimTypes.Role);

            if (!int.TryParse(userIdClaim, out var userId) || string.IsNullOrEmpty(role))
                return Results.Unauthorized();

            var result = await handler.HandleAsync(id, userId, role, ct);
            if (result.IsFailed)
                return result.ToProblemDetails();

            return Results.Ok(result.Value);
        })
        .RequireAuthorization(policy => policy.RequireRole("Admin", "Trainer"))
        .CacheOutput(x => x.Expire(TimeSpan.FromSeconds(30)).Tag(CacheTags.TrainingSessions))
        .RequireRateLimiting(RateLimitingPolicies.ApiStandard)
        .WithTags("Sessions");
    }
}
