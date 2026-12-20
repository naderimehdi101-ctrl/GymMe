namespace GymMe.Tests.Features.Memberships;

public class CreateMembershipHandlerTests
{
    [Fact]
    public async Task HandleAsync_ValidRequest_CreatesMembershipAndReturnsSuccess()
    {
        var (connection, db) = await TestDbHelper.CreateAppDbContextAsync();
        await using var _ = db;
        await using var __ = connection;

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var plan = new GymMe.Models.GymPlan { Name = "Pro", Price = 59.99m };
        db.Plans.Add(plan);
        await db.SaveChangesAsync();

        var initialVersion = Guid.NewGuid();
        var member = new Member
        {
            Name = "Jordan",
            DateOfBirth = today.AddYears(-28),
            GymPlanId = plan.Id,
            Version = initialVersion
        };
        db.Members.Add(member);
        await db.SaveChangesAsync();

        var handler = new CreateMembershipHandler(db);
        var request = new CreateMembershipRequest(member.Id, plan.Id, DurationMonths: 3);

        var result = await handler.HandleAsync(request, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.True(result.Value.ID > 0);
        Assert.Equal(member.Id, result.Value.MemberId);
        Assert.Equal("Jordan", result.Value.MemberName);
        Assert.Equal(plan.Id, result.Value.GymPlanId);
        Assert.Equal("Pro", result.Value.GymPlanName);
        Assert.Equal(59.99m, result.Value.PricePaid);
        Assert.Equal(today, result.Value.StartDate);
        Assert.Equal(today.AddMonths(3), result.Value.EndDate);
        Assert.True(result.Value.IsActive);

        var savedMembership = await db.Memberships.FirstOrDefaultAsync(x => x.Id == result.Value.ID);
        Assert.NotNull(savedMembership);
        Assert.Equal(3, savedMembership.DurationMonths);
        Assert.Equal(today.AddMonths(3), savedMembership.EndDate);

        var updatedMember = await db.Members.FindAsync(member.Id);
        Assert.NotNull(updatedMember);
        Assert.NotEqual(initialVersion, updatedMember.Version);
    }

    [Fact]
    public async Task HandleAsync_MemberNotFound_ReturnsFailure()
    {
        var (connection, db) = await TestDbHelper.CreateAppDbContextAsync();
        await using var _ = db;
        await using var __ = connection;

        var plan = new GymMe.Models.GymPlan { Name = "Basic", Price = 29.99m };
        db.Plans.Add(plan);
        await db.SaveChangesAsync();

        var handler = new CreateMembershipHandler(db);
        var request = new CreateMembershipRequest(MemberId: 999, GymPlanId: plan.Id, DurationMonths: 1);

        var result = await handler.HandleAsync(request, CancellationToken.None);

        Assert.True(result.IsFailed);
        Assert.IsType<NotFoundError>(result.Errors.First());
        Assert.Equal("Member with ID '999' was not found.", result.Errors.First().Message);
        Assert.Empty(await db.Memberships.ToListAsync());
    }

    [Fact]
    public async Task HandleAsync_PlanNotFound_ReturnsFailure()
    {
        var (connection, db) = await TestDbHelper.CreateAppDbContextAsync();
        await using var _ = db;
        await using var __ = connection;

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var plan = new GymMe.Models.GymPlan { Name = "Basic", Price = 29.99m };
        db.Plans.Add(plan);
        await db.SaveChangesAsync();

        var member = new Member { Name = "Alex", DateOfBirth = today.AddYears(-24), GymPlanId = plan.Id };
        db.Members.Add(member);
        await db.SaveChangesAsync();

        var handler = new CreateMembershipHandler(db);
        var request = new CreateMembershipRequest(MemberId: member.Id, GymPlanId: 999, DurationMonths: 1);

        var result = await handler.HandleAsync(request, CancellationToken.None);

        Assert.True(result.IsFailed);
        Assert.IsType<NotFoundError>(result.Errors.First());
        Assert.Equal("Plan with ID '999' was not found.", result.Errors.First().Message);
        Assert.Empty(await db.Memberships.ToListAsync());
    }

    [Fact]
    public async Task HandleAsync_MemberAlreadyHasActiveMembership_ReturnsFailure()
    {
        var (connection, db) = await TestDbHelper.CreateAppDbContextAsync();
        await using var _ = db;
        await using var __ = connection;

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var plan = new GymMe.Models.GymPlan { Name = "Gold", Price = 49.99m };
        db.Plans.Add(plan);
        await db.SaveChangesAsync();

        var member = new Member { Name = "Sam", DateOfBirth = today.AddYears(-30), GymPlanId = plan.Id };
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

        var handler = new CreateMembershipHandler(db);
        var request = new CreateMembershipRequest(MemberId: member.Id, GymPlanId: plan.Id, DurationMonths: 1);

        var result = await handler.HandleAsync(request, CancellationToken.None);

        Assert.True(result.IsFailed);
        Assert.IsType<ConflictError>(result.Errors.First());
        Assert.Equal("Member has already an active Membership!", result.Errors.First().Message);
        Assert.Equal(1, await db.Memberships.CountAsync());
    }

    [Fact]
    public async Task HandleAsync_PreviousMembershipExpired_CreatesNewMembershipAndReturnsSuccess()
    {
        var (connection, db) = await TestDbHelper.CreateAppDbContextAsync();
        await using var _ = db;
        await using var __ = connection;

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var plan = new GymMe.Models.GymPlan { Name = "Gold", Price = 49.99m };
        db.Plans.Add(plan);
        await db.SaveChangesAsync();

        var member = new Member { Name = "Sam", DateOfBirth = today.AddYears(-30), GymPlanId = plan.Id };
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

        var handler = new CreateMembershipHandler(db);
        var request = new CreateMembershipRequest(MemberId: member.Id, GymPlanId: plan.Id, DurationMonths: 6);

        var result = await handler.HandleAsync(request, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(today.AddMonths(6), result.Value.EndDate);
        Assert.Equal(2, await db.Memberships.CountAsync());
    }
}
