
namespace GymMe.Features.Membership.GetAllMembership;

public static class GetAllMembershipEndpoint
{
    public static void MapGetAllMembershipEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapGet("/membership", async
        (
            GetAllMembershipHandler handler,
            CancellationToken ct,
            int? lastId = null,
            int pageSize = 20
            ) =>
        {
            var result = await handler.HandleAsync(lastId, pageSize, ct);
            if (result.IsFailed)
                return result.ToProblemDetails();

            return Results.Ok(result.Value);
        })
        .CacheOutput(x => x.Expire(TimeSpan.FromSeconds(30)).Tag(CacheTags.Memberships))
        .RequireRateLimiting(RateLimitingPolicies.ApiStandard)
        .WithTags("Memberships");
    }
}