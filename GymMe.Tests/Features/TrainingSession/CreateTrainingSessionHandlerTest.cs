
using GymMe.Tests.Helpers;
using GymMe.Models;

namespace GymMe.Tests.Features.TrainingSession;

public class CreateTrainingSessionHandlerTest
{
    [Fact]
    public async Task HandleAsync_ValidRequest_SavesAndReturnsScheduledSession()
    {
        var (connection, db) = await TestDbHelper.CreateAppDbContextAsync();
        await using var _ = db;
        await using var __ = connection;

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var scheduledAt = DateTime.UtcNow.AddDays(1);

        var trainer = new User { Email = "trainer@gymme.com", PasswordHash = "Trainer123", Role = Role.Trainer };
        var plan = new GymMe.Models.GymPlan { Name = "Basic", Price = 29.99m };
        db.Users.Add(trainer);
        db.Plans.Add(plan);
        await db.SaveChangesAsync();

        var member = new Member { Name = "Alex", DateOfBirth = today.AddYears(-25), GymPlanId = plan.Id };
        db.Members.Add(member);
        await db.SaveChangesAsync();

        db.Memberships.Add(new Membership
        {
            MemberId = member.Id,
            GymPlanId = plan.Id,
            StartDate = today,
            EndDate = today.AddMonths(1),
            DurationMonths = 1,
            Status = MembershipStatus.Active
        });
        await db.SaveChangesAsync();

        var handler = new CreateTrainingSessionHandler(db);
        var request = new TrainingSessionRequest(member.Id, scheduledAt, 60, "Boxing");

        var result = await handler.HandleAsync(trainer.Id, request, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(trainer.Id, result.Value.TrainerId);
        Assert.Equal(member.Id, result.Value.MemberId);
        Assert.Equal(scheduledAt.AddMinutes(60), result.Value.EndTime);
        Assert.Equal(Status.Scheduled, result.Value.Status);
    }

    [Fact]
    public async Task HandleAsync_MemberHasNoActiveMembership_ReturnsFailure()
    {
        var (connection, db) = await TestDbHelper.CreateAppDbContextAsync();
        await using var _ = db;
        await using var __ = connection;

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var scheduledAt = DateTime.UtcNow.AddDays(1).Date.AddHours(10);

        var trainer = new User { Email = "trainer@gymme.com", PasswordHash = "Trainer123", Role = Role.Trainer };
        var plan = new GymMe.Models.GymPlan { Name = "Basic", Price = 29.99m };
        db.Users.Add(trainer);
        db.Plans.Add(plan);
        await db.SaveChangesAsync();

        var member = new Member
        {
            Name = "Alex",
            DateOfBirth = today.AddYears(-25),
            GymPlanId = plan.Id
        };
        db.Members.Add(member);
        await db.SaveChangesAsync();

        var handler = new CreateTrainingSessionHandler(db);
        var request = new TrainingSessionRequest(member.Id, scheduledAt, 60, "Boxing");

        var result = await handler.HandleAsync(trainer.Id, request, CancellationToken.None);

        Assert.True(result.IsFailed);
        Assert.IsType<ConflictError>(result.Errors.First());
        Assert.Equal("Member has no active membership!", result.Errors.First().Message);
        Assert.Empty(await db.TrainingSessions.ToListAsync());
    }

    [Fact]
    public async Task HandleAsync_MemberMembershipExpired_ReturnsFailure()
    {
        var (connection, db) = await TestDbHelper.CreateAppDbContextAsync();
        await using var _ = db;
        await using var __ = connection;

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var scheduleAt = DateTime.UtcNow.AddDays(1).Date.AddHours(10);

        var trainer = new User { Email = "trainer@gymme.com", PasswordHash = "trainer123", Role = Role.Trainer };
        var plan = new GymMe.Models.GymPlan { Name = "Basic", Price = 29.99m };
        db.Users.Add(trainer);
        db.Plans.Add(plan);
        await db.SaveChangesAsync();

        var member = new Member
        {
            Name = "Alex",
            DateOfBirth = today.AddYears(-25),
            GymPlanId = plan.Id
        };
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

        var handler = new CreateTrainingSessionHandler(db);
        var request = new TrainingSessionRequest(member.Id, scheduleAt, 60, "Upper Body");

        var result = await handler.HandleAsync(trainer.Id, request, CancellationToken.None);

        Assert.True(result.IsFailed);
        Assert.IsType<ConflictError>(result.Errors.First());
        Assert.Equal("Member has no active membership!", result.Errors.First().Message);
        Assert.Empty(await db.TrainingSessions.ToListAsync());
    }

    [Fact]
    public async Task HandleAsync_TrainerHasOverlappingSession_ReturnsFailure()
    {
        var (connection, db) = await TestDbHelper.CreateAppDbContextAsync();
        await using var _ = db;
        await using var __ = connection;

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var baseTime = DateTime.UtcNow.AddDays(1).Date.AddHours(10); // Tomorrow 10:00 UTC

        var trainer = new User { Email = "trainer@gymme.com", PasswordHash = "Trainer123", Role = Role.Trainer };
        var plan = new GymMe.Models.GymPlan { Name = "Gold", Price = 49.99m };
        db.Users.Add(trainer);
        db.Plans.Add(plan);
        await db.SaveChangesAsync();

        var member1 = new Member { Name = "Alex", DateOfBirth = today.AddYears(-25), GymPlanId = plan.Id };
        var member2 = new Member { Name = "Sam", DateOfBirth = today.AddYears(-30), GymPlanId = plan.Id };
        db.Members.AddRange(member1, member2);
        await db.SaveChangesAsync();

        db.Memberships.AddRange(
        new Membership
        {
            MemberId = member1.Id,
            GymPlanId = plan.Id,
            StartDate = today,
            EndDate = today.AddMonths(1),
            DurationMonths = 1,
            Status = MembershipStatus.Active
        },
        new Membership
        {
            MemberId = member2.Id,
            GymPlanId = plan.Id,
            StartDate = today,
            EndDate = today.AddMonths(1),
            DurationMonths = 1,
            Status = MembershipStatus.Active
        });
        await db.SaveChangesAsync();

        db.TrainingSessions.Add(new GymMe.Models.TrainingSession
        {
            TrainerId = trainer.Id,
            MemberId = member1.Id,
            ScheduleAt = baseTime,
            SessionDuration = 60,
            EndTime = baseTime.AddMinutes(60),
            FocusArea = "Cardio",
            Status = Status.Scheduled
        });
        await db.SaveChangesAsync();

        var handler = new CreateTrainingSessionHandler(db);

        var overlappingRequest = new TrainingSessionRequest(
            MemberId: member2.Id,
            ScheduleAt: baseTime.AddMinutes(30),
            SessionDuration: 60,
            FocusArea: "Strength Training"
        );

        var result = await handler.HandleAsync(trainer.Id, overlappingRequest, CancellationToken.None);

        Assert.True(result.IsFailed);
        Assert.IsType<ConflictError>(result.Errors.First());
        Assert.Equal(
            "The trainer or member already has a scheduled session overlapping this time slot!",
            result.Errors.First().Message);
        Assert.Equal(1, await db.TrainingSessions.CountAsync());
    }

    [Fact]
    public async Task HandleAsync_MemberHasOverlappingSessionWithAnotherTrainer_ReturnsFailure()
    {
        var (connection, db) = await TestDbHelper.CreateAppDbContextAsync();
        await using var _ = db;
        await using var __ = connection;

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var baseTime = DateTime.UtcNow.AddDays(1).Date.AddHours(14);

        var trainer1 = new User { Email = "trainer1@gymme.com", PasswordHash = "hash1234", Role = Role.Trainer };
        var trainer2 = new User { Email = "trainer2@gymme.com", PasswordHash = "hash1234", Role = Role.Trainer };
        var plan = new GymMe.Models.GymPlan { Name = "Gold", Price = 49.99m };
        db.Users.AddRange(trainer1, trainer2);
        db.Plans.Add(plan);
        await db.SaveChangesAsync();

        var member = new Member { Name = "Alex", DateOfBirth = today.AddYears(-25), GymPlanId = plan.Id };
        db.Members.Add(member);
        await db.SaveChangesAsync();

        db.Memberships.Add(new Membership
        {
            MemberId = member.Id,
            GymPlanId = plan.Id,
            StartDate = today,
            EndDate = today.AddMonths(1),
            DurationMonths = 1,
            Status = MembershipStatus.Active
        });

        db.TrainingSessions.Add(new GymMe.Models.TrainingSession
        {
            TrainerId = trainer1.Id,
            MemberId = member.Id,
            ScheduleAt = baseTime,
            SessionDuration = 60,
            EndTime = baseTime.AddMinutes(60),
            FocusArea = "Mobility",
            Status = Status.Scheduled
        });
        await db.SaveChangesAsync();

        var handler = new CreateTrainingSessionHandler(db);

        var overlappingRequest = new TrainingSessionRequest(
            MemberId: member.Id,
            ScheduleAt: baseTime,
            SessionDuration: 45,
            FocusArea: "Core"
        );

        var result = await handler.HandleAsync(trainer2.Id, overlappingRequest, CancellationToken.None);

        Assert.True(result.IsFailed);
        Assert.IsType<ConflictError>(result.Errors.First());
        Assert.Equal(
            "The trainer or member already has a scheduled session overlapping this time slot!",
            result.Errors.First().Message);
        Assert.Equal(1, await db.TrainingSessions.CountAsync());
    }

    [Fact]
    public async Task HandleAsync_OverlappingSessionIsCancelled_ReturnsSuccess()
    {
        var (connection, db) = await TestDbHelper.CreateAppDbContextAsync();
        await using var _ = db;
        await using var __ = connection;

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var baseTime = DateTime.UtcNow.AddDays(1).Date.AddHours(16); // Tomorrow 16:00 UTC

        var trainer = new User { Email = "trainer@gymme.com", PasswordHash = "hash1234", Role = Role.Trainer };
        var plan = new GymMe.Models.GymPlan { Name = "Gold", Price = 49.99m };
        db.Users.Add(trainer);
        db.Plans.Add(plan);
        await db.SaveChangesAsync();

        var member = new Member { Name = "Alex", DateOfBirth = today.AddYears(-25), GymPlanId = plan.Id };
        db.Members.Add(member);
        await db.SaveChangesAsync();

        db.Memberships.Add(new Membership
        {
            MemberId = member.Id,
            GymPlanId = plan.Id,
            StartDate = today,
            EndDate = today.AddMonths(1),
            DurationMonths = 1,
            Status = MembershipStatus.Active
        });

        db.TrainingSessions.Add(new GymMe.Models.TrainingSession
        {
            TrainerId = trainer.Id,
            MemberId = member.Id,
            ScheduleAt = baseTime,
            SessionDuration = 60,
            EndTime = baseTime.AddMinutes(60),
            FocusArea = "Legs",
            Status = Status.Cancelled
        });
        await db.SaveChangesAsync();

        var handler = new CreateTrainingSessionHandler(db);
        var request = new TrainingSessionRequest(member.Id, baseTime, 60, "Legs");

        var result = await handler.HandleAsync(trainer.Id, request, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(Status.Scheduled, result.Value.Status);
        Assert.Equal(2, await db.TrainingSessions.CountAsync());
    }
}