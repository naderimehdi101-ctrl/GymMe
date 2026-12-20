using GymMe.Tests.Helpers;

namespace GymMe.Tests.Features.GymPlan;

public class CreatePlanHandlerTest
{
    [Fact]
    public async Task HandleAsync_ValidRequest_SavesAndReturnsSuccess()
    {
        var (connection, db) = await TestDbHelper.CreateAppDbContextAsync();
        await using var _ = db;
        await using var __ = connection;

        var handler = new CreatePlanHandler(db);
        var request = new CreatePlanRequest("Basic", 29.99m);

        var result = await handler.HandleAsync(request, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.True(result.Value.Id > 0);
        Assert.Equal("Basic", result.Value.Name);
        Assert.Equal(29.99m, result.Value.Price);

        var savedPlan = await db.Plans.FirstOrDefaultAsync(x => x.Id == result.Value.Id);

        Assert.NotNull(savedPlan);
        Assert.Equal("Basic", savedPlan.Name);
        Assert.Equal(29.99m, savedPlan.Price);
    }
}