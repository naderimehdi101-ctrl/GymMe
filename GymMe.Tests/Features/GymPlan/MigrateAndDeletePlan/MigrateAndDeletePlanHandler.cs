namespace GymMe.Tests.Features.GymPlans;

public class MigrateAndDeletePlanHandlerTests
{
    [Fact]
    public async Task HandleAsync_SameSourceAndTargetPlanId_ReturnsFailure()
    {
        var (connection, db) = await TestDbHelper.CreateAppDbContextAsync();
        await using var _ = db;
        await using var __ = connection;

        var plan = new GymMe.Models.GymPlan { Name = "Basic", Price = 29.99m };
        db.Plans.Add(plan);
        await db.SaveChangesAsync();

        var handler = new MigrateAndDeletePlanHandler(db);

        var result = await handler.HandleAsync(plan.Id, plan.Id);

        Assert.True(result.IsFailed);
        Assert.IsType<ConflictError>(result.Errors.First());
        Assert.Equal("Source and target plan cannot be the same!", result.Errors.First().Message);
        Assert.NotNull(await db.Plans.FindAsync(plan.Id));
    }

    [Fact]
    public async Task HandleAsync_OldPlanNotFound_ReturnsFailure()
    {
        var (connection, db) = await TestDbHelper.CreateAppDbContextAsync();
        await using var _ = db;
        await using var __ = connection;

        var targetPlan = new GymMe.Models.GymPlan { Name = "Gold", Price = 49.99m };
        db.Plans.Add(targetPlan);
        await db.SaveChangesAsync();

        var handler = new MigrateAndDeletePlanHandler(db);

        var result = await handler.HandleAsync(oldPlanId: 999, targetPlanId: targetPlan.Id);

        Assert.True(result.IsFailed);
        Assert.IsType<NotFoundError>(result.Errors.First());
        Assert.Equal("Plan with ID '999' was not found.", result.Errors.First().Message);
        Assert.NotNull(await db.Plans.FindAsync(targetPlan.Id));
    }

    [Fact]
    public async Task HandleAsync_TargetPlanNotFound_ReturnsFailure()
    {
        var (connection, db) = await TestDbHelper.CreateAppDbContextAsync();
        await using var _ = db;
        await using var __ = connection;

        var oldPlan = new GymMe.Models.GymPlan { Name = "Basic", Price = 29.99m };
        db.Plans.Add(oldPlan);
        await db.SaveChangesAsync();

        var handler = new MigrateAndDeletePlanHandler(db);

        var result = await handler.HandleAsync(oldPlanId: oldPlan.Id, targetPlanId: 999);

        Assert.True(result.IsFailed);
        Assert.IsType<NotFoundError>(result.Errors.First());
        Assert.Equal("Plan with ID '999' was not found.", result.Errors.First().Message);
        Assert.NotNull(await db.Plans.FindAsync(oldPlan.Id));
    }

    [Fact]
    public async Task HandleAsync_ValidPlans_MigratesMembersAndMembershipsAndDeletesOldPlan()
    {
        var (connection, db) = await TestDbHelper.CreateAppDbContextAsync();
        await using var _ = db;
        await using var __ = connection;

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var oldPlan = new GymMe.Models.GymPlan { Name = "Starter", Price = 19.99m };
        var targetPlan = new GymMe.Models.GymPlan { Name = "Pro", Price = 59.99m };
        var unrelatedPlan = new GymMe.Models.GymPlan { Name = "VIP", Price = 99.99m };
        db.Plans.AddRange(oldPlan, targetPlan, unrelatedPlan);
        await db.SaveChangesAsync();

        var migratedMember1 = new GymMe.Models.Member { Name = "Alex", DateOfBirth = today.AddYears(-25), GymPlanId = oldPlan.Id };
        var migratedMember2 = new GymMe.Models.Member { Name = "Sam", DateOfBirth = today.AddYears(-28), GymPlanId = oldPlan.Id };
        var untouchedMember = new GymMe.Models.Member { Name = "Jordan", DateOfBirth = today.AddYears(-32), GymPlanId = unrelatedPlan.Id };
        db.Members.AddRange(migratedMember1, migratedMember2, untouchedMember);
        await db.SaveChangesAsync();

        var migratedMembership = new Membership
        {
            MemberId = migratedMember1.Id,
            GymPlanId = oldPlan.Id,
            StartDate = today,
            EndDate = today.AddMonths(1),
            DurationMonths = 1,
            Status = MembershipStatus.Active
        };
        var untouchedMembership = new Membership
        {
            MemberId = untouchedMember.Id,
            GymPlanId = unrelatedPlan.Id,
            StartDate = today,
            EndDate = today.AddMonths(1),
            DurationMonths = 1,
            Status = MembershipStatus.Active
        };
        db.Memberships.AddRange(migratedMembership, untouchedMembership);
        await db.SaveChangesAsync();

        var handler = new MigrateAndDeletePlanHandler(db);

        var result = await handler.HandleAsync(oldPlan.Id, targetPlan.Id);

        Assert.True(result.IsSuccess);
        Assert.Null(await db.Plans.AsNoTracking().FirstOrDefaultAsync(p => p.Id == oldPlan.Id));
        Assert.NotNull(await db.Plans.AsNoTracking().FirstOrDefaultAsync(p => p.Id == targetPlan.Id));

        var members = await db.Members.AsNoTracking().ToListAsync();
        Assert.All(members.Where(m => m.Id == migratedMember1.Id || m.Id == migratedMember2.Id),
            m => Assert.Equal(targetPlan.Id, m.GymPlanId));
        Assert.Equal(unrelatedPlan.Id, members.Single(m => m.Id == untouchedMember.Id).GymPlanId);

        var updatedMembership = await db.Memberships.AsNoTracking().SingleAsync(m => m.Id == migratedMembership.Id);
        Assert.Equal(targetPlan.Id, updatedMembership.GymPlanId);
        var otherMembership = await db.Memberships.AsNoTracking().SingleAsync(m => m.Id == untouchedMembership.Id);
        Assert.Equal(unrelatedPlan.Id, otherMembership.GymPlanId);
    }
}
