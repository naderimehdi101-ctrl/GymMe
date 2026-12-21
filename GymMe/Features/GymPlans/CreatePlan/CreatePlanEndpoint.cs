namespace GymMe.Features.GymPlans.CreatePlan;

public sealed class CreatePlanEndpoint : IEndpoint
{
    public static void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/plans", async
        (
            CreatePlanRequest request,
            CreatePlanHandler handler,
            IOutputCacheStore cache,
            CancellationToken ct
            ) =>
        {
            var result = await handler.HandleAsync(request, ct);
            if (result.IsFailed)
                return result.ToProblemDetails();

            await cache.EvictByTagAsync(CacheTags.Plans, ct);

            return Results.Created($"/plans/{result.Value.Id}", result.Value);
        })
        .AddEndpointFilter<ValidationFilter<CreatePlanRequest>>()
        .AddEndpointFilter<IdempotencyFilter>()
        .RequireAuthorization("Admin")
        .WithTags("GymPlans");
    }
}