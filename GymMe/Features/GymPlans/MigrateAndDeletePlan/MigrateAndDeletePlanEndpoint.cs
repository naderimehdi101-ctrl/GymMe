namespace GymMe.Features.GymPlans.MigrateAndDeletePlan;

public sealed class MigrateAndDeletePlanEndpoint : IEndpoint
{
    public static void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("/plans/{oldPlanId:int}/migrate/{targetPlanId:int}", async (
            int oldPlanId,
            int targetPlanId,
            MigrateAndDeletePlanHandler handler,
            IOutputCacheStore cache,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(oldPlanId, targetPlanId);
            if (result.IsFailed)
                return result.ToProblemDetails();

            await cache.EvictByTagsAsync(
                ct,
                CacheTags.Plans,
                CacheTags.Members,
                CacheTags.Memberships);

            return Results.NoContent();
        })
        .RequireAuthorization("Admin")
        .WithTags("GymPlans");
    }
}
