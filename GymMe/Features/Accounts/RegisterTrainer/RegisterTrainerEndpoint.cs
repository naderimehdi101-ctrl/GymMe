namespace GymMe.Features.Accounts.RegisterTrainer;

public sealed class RegisterTrainerEndpoint : IEndpoint
{
    public static void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/accounts/trainer", async (
            RegisterTrainerRequest request,
            RegisterTrainerHandler handler,
            CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(request, ct);
            if (result.IsFailed)
                return result.ToProblemDetails();

            return Results.Created($"/accounts/trainer/{result.Value.ID}", result.Value);
        })
        .AddEndpointFilter<ValidationFilter<RegisterTrainerRequest>>()
        .AddEndpointFilter<IdempotencyFilter>()
        .RequireAuthorization("Admin")
        .WithTags("Accounts");
    }
}