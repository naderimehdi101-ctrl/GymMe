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
            var userId = user.GetUserId();
            var role = user.GetRole();

            if (userId is null || role is null)
                return Results.Unauthorized();

            var result = await handler.HandleAsync(id, userId.Value, role.Value, ct);
            if (result.IsFailed)
                return result.ToProblemDetails();

            await cache.EvictByTagAsync(CacheTags.TrainingSessions, ct);

            return Results.Ok(new { Message = "Training session successfully removed!" });
        })
        .RequireAuthorization(policy => policy.RequireRole("Admin", "Trainer"))
        .WithTags("Sessions");
    }
}
