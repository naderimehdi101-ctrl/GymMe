
namespace GymMe.Features.Memberships.GetAllMembership;

public static class GetAllMembershipEndpoint
{
    public static void MapGetAllMembershipEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/membership", async
        (
            GetAllMembershipHandler handler,
            [AsParameters] PaginationQuery query,
            CancellationToken ct
            ) =>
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