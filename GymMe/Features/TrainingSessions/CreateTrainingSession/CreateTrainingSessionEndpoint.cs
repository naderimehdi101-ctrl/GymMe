
namespace GymMe.Features.TrainingSessions.CreateTrainingSession;

public static class CreateTrainingSessionEndpoint
{
    public static void MapCreateTrainingSessionEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/session", async
        (
            ClaimsPrincipal user,
            TrainingSessionRequest request,
            CreateTrainingSessionHandler handler,
            IOutputCacheStore cache,
            CancellationToken ct) =>
        {
            var userIdClaim = user.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdClaim, out var trainerId))
                return Results.Unauthorized();
                
            var result = await handler.HandleAsync(trainerId, request, ct);
            if (result.IsFailed)
                return result.ToProblemDetails();

            await cache.EvictByTagAsync(CacheTags.TrainingSessions, ct);

            return Results.Created($"/session/{result.Value.Id}", result.Value);
        })
        .RequireAuthorization("Trainer")
        .AddEndpointFilter<ValidationFilter<TrainingSessionRequest>>()
        .AddEndpointFilter<IdempotencyFilter>()
        .WithTags("Sessions");
    }
}