namespace GymMe.Tests.Features.Members;

public class DeleteMemberHandlerTests
{
    [Fact]
    public async Task HandleAsync_MemberNotFound_ReturnsFailure()
    {
        var (connection, db) = await TestDbHelper.CreateAppDbContextAsync();
        await using var _ = db;
        await using var __ = connection;

        var handler = new DeleteMemberHandler(db);

        var result = await handler.HandleAsync(id: 999, CancellationToken.None);

        Assert.True(result.IsFailed);
        Assert.IsType<NotFoundError>(result.Errors.First());
        Assert.Equal("Member with ID '999' was not found.", result.Errors.First().Message);
    }

    [Fact]
    public async Task HandleAsync_MemberHasActiveMembership_ReturnsFailure()
    {
        var (connection, db) = await TestDbHelper.CreateAppDbContextAsync();
        await using var _ = db;
        await using var __ = connection;

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var plan = new GymMe.Models.GymPlan { Name = "Gold", Price = 49.99m };
        db.Plans.Add(plan);
        await db.SaveChangesAsync();

        var member = new Member { Name = "Alex", DateOfBirth = today.AddYears(-25), GymPlanId = plan.Id };
        db.Members.Add(member);
        await db.SaveChangesAsync();

        db.Memberships.Add(new Membership
        {
            MemberId = member.Id,
            GymPlanId = plan.Id,
            StartDate = today.AddDays(-10),
            EndDate = today.AddDays(20),
            DurationMonths = 1,
            Status = MembershipStatus.Active
        });
        await db.SaveChangesAsync();

        var handler = new DeleteMemberHandler(db);

        var result = await handler.HandleAsync(member.Id, CancellationToken.None);

        Assert.True(result.IsFailed);
        Assert.IsType<ConflictError>(result.Errors.First());
        Assert.Equal("Member has an active membership!", result.Errors.First().Message);
        Assert.NotNull(await db.Members.FindAsync(member.Id));
    }

    [Fact]
    public async Task HandleAsync_MemberHasOnlyExpiredMembership_DeletesAndReturnsSuccess()
    {
        var (connection, db) = await TestDbHelper.CreateAppDbContextAsync();
        await using var _ = db;
        await using var __ = connection;

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var plan = new GymMe.Models.GymPlan { Name = "Basic", Price = 29.99m };
        db.Plans.Add(plan);
        await db.SaveChangesAsync();

        var member = new Member { Name = "Sam", DateOfBirth = today.AddYears(-28), GymPlanId = plan.Id };
        db.Members.Add(member);
        await db.SaveChangesAsync();

        db.Memberships.Add(new Membership
        {
            MemberId = member.Id,
            GymPlanId = plan.Id,
            StartDate = today.AddMonths(-2),
            EndDate = today.AddDays(-1),
            DurationMonths = 1,
            Status = MembershipStatus.Expired
        });
        await db.SaveChangesAsync();

        var handler = new DeleteMemberHandler(db);

        var result = await handler.HandleAsync(member.Id, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Null(await db.Members.FindAsync(member.Id));
    }
}
