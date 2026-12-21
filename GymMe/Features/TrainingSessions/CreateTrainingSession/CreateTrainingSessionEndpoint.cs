namespace GymMe.Features.TrainingSessions.CreateTrainingSession;

public sealed class CreateTrainingSessionEndpoint : IEndpoint
{
    public static void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/session", async (
            ClaimsPrincipal user,
            TrainingSessionRequest request,
            CreateTrainingSessionHandler handler,
            IOutputCacheStore cache,
            CancellationToken ct) =>
        {
            var trainerId = user.GetUserId();
            if (trainerId is null)
                return Results.Unauthorized();

            var result = await handler.HandleAsync(trainerId.Value, request, ct);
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
