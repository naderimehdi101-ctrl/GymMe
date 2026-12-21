namespace GymMe.Features.GymPlans.DeletePlan;

public sealed class DeletePlanEndpoint : IEndpoint
{
    public static void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("/plans/{id:int}", async
        (
            int id,
            DeletePlanHandler handler,
            IOutputCacheStore cache,
            CancellationToken ct
            ) =>
        {
            var result = await handler.HandleAsync(id, ct);
            if (result.IsFailed)
                return result.ToProblemDetails();

            await cache.EvictByTagAsync(CacheTags.Plans, ct);

            return Results.Ok(new { Message = "Plan successfully removed!" });
        })
        .RequireAuthorization("Admin")
        .WithTags("GymPlans");
    }
}