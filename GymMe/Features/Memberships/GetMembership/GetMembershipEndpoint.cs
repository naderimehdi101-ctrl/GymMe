namespace GymMe.Features.Memberships.GetMembership;

public sealed class GetMembershipEndpoint : IEndpoint
{
    public static void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/memberships/{id:int}", async (
            int id,
            GetMembershipHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(id, ct);
            if (result.IsFailed)
                return result.ToProblemDetails();

            return Results.Ok(result.Value);
        })
        .RequireAuthorization("Admin")
        .CacheOutput(x => x.Expire(TimeSpan.FromSeconds(30)).Tag(CacheTags.Memberships))
        .RequireRateLimiting(RateLimitingPolicies.ApiStandard)
        .WithTags("Memberships");
    }
}
