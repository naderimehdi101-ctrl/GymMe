namespace GymMe.Features.TrainingSessions.GetAllTrainingSessions;

public static class GetAllTrainingSessionEndpoint
{
    public static void MapGetAllTrainingSessionEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/sessions", async (
            ClaimsPrincipal user,
            GetAllTrainingSessionHandler handler,
            [AsParameters] PaginationQuery query,
            CancellationToken ct) =>
        {
            var userIdClaim = user.FindFirstValue(ClaimTypes.NameIdentifier);
            var role = user.FindFirstValue(ClaimTypes.Role);

            if (!int.TryParse(userIdClaim, out var userId) || string.IsNullOrEmpty(role))
                return Results.Unauthorized();

            var result = await handler.HandleAsync(userId, role, query, ct);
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
