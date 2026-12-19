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
            var userId = user.GetUserId();
            var role = user.GetRole();

            if (userId is null || role is null)
                return Results.Unauthorized();

            var result = await handler.HandleAsync(id, userId.Value, role.Value, ct);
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
