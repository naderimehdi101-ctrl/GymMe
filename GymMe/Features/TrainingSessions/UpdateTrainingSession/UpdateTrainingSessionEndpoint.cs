namespace GymMe.Features.TrainingSessions.UpdateTrainingSession;

public static class UpdateTrainingSessionEndpoint
{
    public static void MapUpdateTrainingSessionEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPut("/sessions/{id:int}", async (
            int id,
            ClaimsPrincipal user,
            UpdateTrainingSessionRequest request,
            UpdateTrainingSessionHandler handler,
            IOutputCacheStore cache,
            CancellationToken ct) =>
        {
            var userIdClaim = user.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdClaim, out var trainerId))
                return Results.Unauthorized();

            var result = await handler.HandleAsync(id, trainerId, request, ct);
            if (result.IsFailed)
                return result.ToProblemDetails();

            await cache.EvictByTagAsync(CacheTags.TrainingSessions, ct);

            return Results.Ok(new { Message = "Training session successfully updated!" });
        })
        .RequireAuthorization("Trainer")
        .AddEndpointFilter<ValidationFilter<UpdateTrainingSessionRequest>>()
        .WithTags("Sessions");
    }
}
