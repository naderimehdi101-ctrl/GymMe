namespace GymMe.Features.Members.CreateMember;

public sealed class CreateMemberEndpoint : IEndpoint
{
    public static void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/members", async (
            CreateMemberRequest request,
            CreateMemberHandler handler,
            IOutputCacheStore cache,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(request, ct);
            if (result.IsFailed)
                return result.ToProblemDetails();

            await cache.EvictByTagAsync(CacheTags.Members, ct);

            return Results.Created($"/members/{result.Value.Id}", result.Value);
        })
        .RequireAuthorization("Admin")
        .AddEndpointFilter<ValidationFilter<CreateMemberRequest>>()
        .AddEndpointFilter<IdempotencyFilter>()
        .WithTags("Members");
    }
}
