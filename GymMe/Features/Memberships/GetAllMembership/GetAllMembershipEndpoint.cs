namespace GymMe.Features.Memberships.GetAllMembership;

public sealed class GetAllMembershipEndpoint : IEndpoint
{
    public static void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/membership", async (
            GetAllMembershipHandler handler,
            [AsParameters] PaginationQuery query,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(query, ct);
            if (result.IsFailed)
                return result.ToProblemDetails();

            return Results.Ok(result.Value);
        })
        .CacheOutput(x => x.Expire(TimeSpan.FromSeconds(30)).Tag(CacheTags.Memberships))
        .RequireRateLimiting(RateLimitingPolicies.ApiStandard)
        .WithTags("Memberships");
    }
}
