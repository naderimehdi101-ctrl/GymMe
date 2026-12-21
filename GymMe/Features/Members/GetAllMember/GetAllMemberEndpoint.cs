namespace GymMe.Features.Members.GetAllMembers;

public sealed class GetAllMembersEndpoint : IEndpoint
{
    public static void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/members", async (
            GetAllMembersHandler handler,
            [AsParameters] PaginationQuery query,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(query, ct);
            if (result.IsFailed)
                return result.ToProblemDetails();

            return Results.Ok(result.Value);
        })
        .CacheOutput(x => x.Expire(TimeSpan.FromSeconds(30)).Tag(CacheTags.Members))
        .RequireRateLimiting(RateLimitingPolicies.ApiStandard)
        .WithTags("Members");
    }
}
