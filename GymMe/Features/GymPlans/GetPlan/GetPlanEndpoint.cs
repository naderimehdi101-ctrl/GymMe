namespace GymMe.Features.GymPlans.GetPlan;

public sealed class GetPlanEndpoint : IEndpoint
{
    public static void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/plans/{id:int}", async (
            int id,
            GetPlanHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(id, ct);
            if (result.IsFailed)
                return result.ToProblemDetails();

            return Results.Ok(result.Value);
        })
        .RequireRateLimiting(RateLimitingPolicies.ApiStandard)
        .CacheOutput(x => x.Expire(TimeSpan.FromSeconds(30)).Tag(CacheTags.Plans))
        .WithTags("GymPlans");
    }
}
