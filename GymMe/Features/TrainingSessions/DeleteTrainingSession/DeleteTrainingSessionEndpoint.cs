namespace GymMe.Features.TrainingSessions.DeleteTrainingSession;

public static class DeleteTrainingSessionEndpoint
{
    public static void MapDeleteTrainingSessionEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapDelete("/sessions/{id:int}", async (
            int id,
            ClaimsPrincipal user,
            DeleteTrainingSessionHandler handler,
            IOutputCacheStore cache,
            CancellationToken ct) =>
        {
            var userIdClaim = user.FindFirstValue(ClaimTypes.NameIdentifier);
            var role = user.FindFirstValue(ClaimTypes.Role);

            if (!int.TryParse(userIdClaim, out var userId) || string.IsNullOrEmpty(role))
                return Results.Unauthorized();

            var result = await handler.HandleAsync(id, userId, role, ct);
            if (result.IsFailed)
                return result.ToProblemDetails();

            await cache.EvictByTagAsync(CacheTags.TrainingSessions, ct);

            return Results.Ok(new { Message = "Training session successfully removed!" });
        })
        .RequireAuthorization(policy => policy.RequireRole("Admin", "Trainer"))
        .WithTags("Sessions");
    }
}
