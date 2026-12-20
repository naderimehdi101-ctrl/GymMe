namespace GymMe.Tests.Features.TrainingSessions;

public class UpdateTrainingSessionHandlerTests
{
    [Fact]
    public async Task HandleAsync_SessionNotFound_ReturnsFailure()
    {
        var (connection, db) = await TestDbHelper.CreateAppDbContextAsync();
        await using var _ = db;
        await using var __ = connection;

        var handler = new UpdateTrainingSessionHandler(db);
        var request = new UpdateTrainingSessionRequest(
            ScheduleAt: DateTime.UtcNow.AddDays(1),
            SessionDuration: 60,
            FocusArea: "Strength"
        );

        var result = await handler.HandleAsync(id: 999, trainerId: 1, request, CancellationToken.None);

        Assert.True(result.IsFailed);
        Assert.IsType<NotFoundError>(result.Errors.First());
        Assert.Equal("Training Session with ID '999' was not found.", result.Errors.First().Message);
    }

    [Fact]
    public async Task HandleAsync_DifferentTrainer_ReturnsFailure()
    {
        var (connection, db) = await TestDbHelper.CreateAppDbContextAsync();
        await using var _ = db;
        await using var __ = connection;

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var baseTime = DateTime.UtcNow.AddDays(1).Date.AddHours(10);

        var ownerTrainer = new User { Email = "owner@gymme.com", PasswordHash = "hash1234", Role = Role.Trainer };
        var otherTrainer = new User { Email = "other@gymme.com", PasswordHash = "hash1234", Role = Role.Trainer };
        var plan = new GymMe.Models.GymPlan { Name = "Basic", Price = 29.99m };
        db.Users.AddRange(ownerTrainer, otherTrainer);
        db.Plans.Add(plan);
        await db.SaveChangesAsync();

        var member = new Member { Name = "Alex", DateOfBirth = today.AddYears(-25), GymPlanId = plan.Id };
        db.Members.Add(member);
        await db.SaveChangesAsync();

        var session = new GymMe.Models.TrainingSession
        {
            TrainerId = ownerTrainer.Id,
            MemberId = member.Id,
            ScheduleAt = baseTime,
            SessionDuration = 60,
            EndTime = baseTime.AddMinutes(60),
            FocusArea = "Cardio",
            Status = Status.Scheduled
        };
        db.TrainingSessions.Add(session);
        await db.SaveChangesAsync();

        var handler = new UpdateTrainingSessionHandler(db);
        var request = new UpdateTrainingSessionRequest(
            ScheduleAt: baseTime.AddHours(2),
            SessionDuration: 45,
            FocusArea: "Boxing"
        );

        var result = await handler.HandleAsync(session.Id, otherTrainer.Id, request, CancellationToken.None);

        Assert.True(result.IsFailed);
        Assert.IsType<ForbiddenError>(result.Errors.First());
        Assert.Equal("You can only update your own training sessions!", result.Errors.First().Message);
    }

    [Theory]
    [InlineData(Status.Completed)]
    [InlineData(Status.Cancelled)]
    public async Task HandleAsync_SessionNotScheduled_ReturnsFailure(Status nonScheduledStatus)
    {
        var (connection, db) = await TestDbHelper.CreateAppDbContextAsync();
        await using var _ = db;
        await using var __ = connection;

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var baseTime = DateTime.UtcNow.AddDays(1).Date.AddHours(10);

        var trainer = new User { Email = "trainer@gymme.com", PasswordHash = "hash1234", Role = Role.Trainer };
        var plan = new GymMe.Models.GymPlan { Name = "Basic", Price = 29.99m };
        db.Users.Add(trainer);
        db.Plans.Add(plan);
        await db.SaveChangesAsync();

        var member = new Member { Name = "Alex", DateOfBirth = today.AddYears(-25), GymPlanId = plan.Id };
        db.Members.Add(member);
        await db.SaveChangesAsync();

        var session = new GymMe.Models.TrainingSession
        {
            TrainerId = trainer.Id,
            MemberId = member.Id,
            ScheduleAt = baseTime,
            SessionDuration = 60,
            EndTime = baseTime.AddMinutes(60),
            FocusArea = "Cardio",
            Status = nonScheduledStatus
        };
        db.TrainingSessions.Add(session);
        await db.SaveChangesAsync();

        var handler = new UpdateTrainingSessionHandler(db);
        var request = new UpdateTrainingSessionRequest(
            ScheduleAt: baseTime.AddHours(2),
            SessionDuration: 60,
            FocusArea: "Mobility"
        );

        var result = await handler.HandleAsync(session.Id, trainer.Id, request, CancellationToken.None);

        Assert.True(result.IsFailed);
        Assert.IsType<ConflictError>(result.Errors.First());
        Assert.Equal($"Cannot update a session with status '{nonScheduledStatus}'!", result.Errors.First().Message);
    }

    [Fact]
    public async Task HandleAsync_TrainerHasOverlappingSession_ReturnsFailure()
    {
        var (connection, db) = await TestDbHelper.CreateAppDbContextAsync();
        await using var _ = db;
        await using var __ = connection;

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var baseTime = DateTime.UtcNow.AddDays(1).Date.AddHours(10);

        var trainer = new User { Email = "trainer@gymme.com", PasswordHash = "hash1234", Role = Role.Trainer };
        var plan = new GymMe.Models.GymPlan { Name = "Gold", Price = 49.99m };
        db.Users.Add(trainer);
        db.Plans.Add(plan);
        await db.SaveChangesAsync();

        var member1 = new Member { Name = "Alex", DateOfBirth = today.AddYears(-25), GymPlanId = plan.Id };
        var member2 = new Member { Name = "Sam", DateOfBirth = today.AddYears(-28), GymPlanId = plan.Id };
        db.Members.AddRange(member1, member2);
        await db.SaveChangesAsync();

        var sessionToUpdate = new GymMe.Models.TrainingSession
        {
            TrainerId = trainer.Id,
            MemberId = member1.Id,
            ScheduleAt = baseTime,
            SessionDuration = 60,
            EndTime = baseTime.AddMinutes(60),
            FocusArea = "Cardio",
            Status = Status.Scheduled
        };
        var conflictingSession = new GymMe.Models.TrainingSession
        {
            TrainerId = trainer.Id,
            MemberId = member2.Id,
            ScheduleAt = baseTime.AddHours(2),
            SessionDuration = 60,
            EndTime = baseTime.AddHours(3),
            FocusArea = "Core",
            Status = Status.Scheduled
        };
        db.TrainingSessions.AddRange(sessionToUpdate, conflictingSession);
        await db.SaveChangesAsync();

        var handler = new UpdateTrainingSessionHandler(db);
        var request = new UpdateTrainingSessionRequest(
            ScheduleAt: baseTime.AddHours(2).AddMinutes(30),
            SessionDuration: 60,
            FocusArea: "Strength"
        );

        var result = await handler.HandleAsync(sessionToUpdate.Id, trainer.Id, request, CancellationToken.None);

        Assert.True(result.IsFailed);
        Assert.IsType<ConflictError>(result.Errors.First());
        Assert.Equal(
            "The trainer or member already has a scheduled session overlapping this time slot!",
            result.Errors.First().Message);
    }

    [Fact]
    public async Task HandleAsync_MemberHasOverlappingSessionWithAnotherTrainer_ReturnsFailure()
    {
        var (connection, db) = await TestDbHelper.CreateAppDbContextAsync();
        await using var _ = db;
        await using var __ = connection;

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var baseTime = DateTime.UtcNow.AddDays(1).Date.AddHours(10);

        var trainer1 = new User { Email = "trainer1@gymme.com", PasswordHash = "hash1234", Role = Role.Trainer };
        var trainer2 = new User { Email = "trainer2@gymme.com", PasswordHash = "hash1234", Role = Role.Trainer };
        var plan = new GymMe.Models.GymPlan { Name = "Gold", Price = 49.99m };
        db.Users.AddRange(trainer1, trainer2);
        db.Plans.Add(plan);
        await db.SaveChangesAsync();

        var member = new Member { Name = "Alex", DateOfBirth = today.AddYears(-25), GymPlanId = plan.Id };
        db.Members.Add(member);
        await db.SaveChangesAsync();

        var sessionToUpdate = new GymMe.Models.TrainingSession
        {
            TrainerId = trainer1.Id,
            MemberId = member.Id,
            ScheduleAt = baseTime,
            SessionDuration = 60,
            EndTime = baseTime.AddMinutes(60),
            FocusArea = "Cardio",
            Status = Status.Scheduled
        };
        var otherSessionForMember = new GymMe.Models.TrainingSession
        {
            TrainerId = trainer2.Id,
            MemberId = member.Id,
            ScheduleAt = baseTime.AddHours(3),
            SessionDuration = 60,
            EndTime = baseTime.AddHours(4),
            FocusArea = "Mobility",
            Status = Status.Scheduled
        };
        db.TrainingSessions.AddRange(sessionToUpdate, otherSessionForMember);
        await db.SaveChangesAsync();

        var handler = new UpdateTrainingSessionHandler(db);
        var request = new UpdateTrainingSessionRequest(
            ScheduleAt: baseTime.AddHours(3),
            SessionDuration: 45,
            FocusArea: "Boxing"
        );

        var result = await handler.HandleAsync(sessionToUpdate.Id, trainer1.Id, request, CancellationToken.None);

        Assert.True(result.IsFailed);
        Assert.IsType<ConflictError>(result.Errors.First());
        Assert.Equal(
            "The trainer or member already has a scheduled session overlapping this time slot!",
            result.Errors.First().Message);
    }

    [Fact]
    public async Task HandleAsync_ValidRequest_UpdatesSessionAndReturnsSuccess()
    {
        var (connection, db) = await TestDbHelper.CreateAppDbContextAsync();
        await using var _ = db;
        await using var __ = connection;

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var initialTime = DateTime.UtcNow.AddDays(1).Date.AddHours(9);
        var updatedTime = DateTime.UtcNow.AddDays(1).Date.AddHours(14);

        var trainer = new User { Email = "trainer@gymme.com", PasswordHash = "hash1234", Role = Role.Trainer };
        var plan = new GymMe.Models.GymPlan { Name = "Pro", Price = 59.99m };
        db.Users.Add(trainer);
        db.Plans.Add(plan);
        await db.SaveChangesAsync();

        var member = new Member { Name = "Alex", DateOfBirth = today.AddYears(-25), GymPlanId = plan.Id };
        db.Members.Add(member);
        await db.SaveChangesAsync();

        var session = new GymMe.Models.TrainingSession
        {
            TrainerId = trainer.Id,
            MemberId = member.Id,
            ScheduleAt = initialTime,
            SessionDuration = 30,
            EndTime = initialTime.AddMinutes(30),
            FocusArea = "Warmup",
            Status = Status.Scheduled
        };
        db.TrainingSessions.Add(session);
        await db.SaveChangesAsync();

        var handler = new UpdateTrainingSessionHandler(db);
        var request = new UpdateTrainingSessionRequest(
            ScheduleAt: updatedTime,
            SessionDuration: 90,
            FocusArea: "Full Body"
        );

        var result = await handler.HandleAsync(session.Id, trainer.Id, request, CancellationToken.None);

        Assert.True(result.IsSuccess);

        var updated = await db.TrainingSessions.FindAsync(session.Id);
        Assert.NotNull(updated);
        Assert.Equal(updatedTime, updated.ScheduleAt);
        Assert.Equal(90, updated.SessionDuration);
        Assert.Equal(updatedTime.AddMinutes(90), updated.EndTime);
        Assert.Equal("Full Body", updated.FocusArea);
        Assert.Equal(Status.Scheduled, updated.Status);
    }
}
