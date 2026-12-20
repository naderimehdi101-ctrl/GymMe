namespace GymMe.Tests.Features.TrainingSessions;

public class DeleteTrainingSessionHandlerTests
{
    [Fact]
    public async Task HandleAsync_SessionNotFound_ReturnsFailure()
    {
        var (connection, db) = await TestDbHelper.CreateAppDbContextAsync();
        await using var _ = db;
        await using var __ = connection;

        var handler = new DeleteTrainingSessionHandler(db);

        var result = await handler.HandleAsync(id: 999, userId: 1, role: Role.Admin, CancellationToken.None);

        Assert.True(result.IsFailed);
        Assert.IsType<NotFoundError>(result.Errors.First());
        Assert.Equal("Training Session with ID '999' was not found.", result.Errors.First().Message);
    }

    [Fact]
    public async Task HandleAsync_TrainerDeletesAnotherTrainersSession_ReturnsFailure()
    {
        var (connection, db) = await TestDbHelper.CreateAppDbContextAsync();
        await using var _ = db;
        await using var __ = connection;

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var startTime = DateTime.UtcNow.AddDays(-1).Date.AddHours(10);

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
            ScheduleAt = startTime,
            SessionDuration = 60,
            EndTime = startTime.AddMinutes(60),
            FocusArea = "Strength",
            Status = Status.Completed
        };
        db.TrainingSessions.Add(session);
        await db.SaveChangesAsync();

        var handler = new DeleteTrainingSessionHandler(db);

        var result = await handler.HandleAsync(session.Id, otherTrainer.Id, Role.Trainer, CancellationToken.None);

        Assert.True(result.IsFailed);
        Assert.IsType<ForbiddenError>(result.Errors.First());
        Assert.Equal("You can only delete your own training sessions!", result.Errors.First().Message);
        Assert.NotNull(await db.TrainingSessions.FindAsync(session.Id));
    }

    [Fact]
    public async Task HandleAsync_SessionIsScheduled_ReturnsFailure()
    {
        var (connection, db) = await TestDbHelper.CreateAppDbContextAsync();
        await using var _ = db;
        await using var __ = connection;

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var startTime = DateTime.UtcNow.AddDays(1).Date.AddHours(10);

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
            ScheduleAt = startTime,
            SessionDuration = 60,
            EndTime = startTime.AddMinutes(60),
            FocusArea = "Cardio",
            Status = Status.Scheduled
        };
        db.TrainingSessions.Add(session);
        await db.SaveChangesAsync();

        var handler = new DeleteTrainingSessionHandler(db);

        var result = await handler.HandleAsync(session.Id, trainer.Id, Role.Trainer, CancellationToken.None);

        Assert.True(result.IsFailed);
        Assert.IsType<ConflictError>(result.Errors.First());
        Assert.Equal("Cannot delete a scheduled training session! Cancel it first.", result.Errors.First().Message);
        Assert.NotNull(await db.TrainingSessions.FindAsync(session.Id));
    }

    [Theory]
    [InlineData(Status.Completed)]
    [InlineData(Status.Cancelled)]
    public async Task HandleAsync_NonScheduledSessionByOwnerTrainer_DeletesAndReturnsSuccess(Status status)
    {
        var (connection, db) = await TestDbHelper.CreateAppDbContextAsync();
        await using var _ = db;
        await using var __ = connection;

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var startTime = DateTime.UtcNow.AddDays(-1).Date.AddHours(10);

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
            ScheduleAt = startTime,
            SessionDuration = 60,
            EndTime = startTime.AddMinutes(60),
            FocusArea = "Mobility",
            Status = status
        };
        db.TrainingSessions.Add(session);
        await db.SaveChangesAsync();

        var handler = new DeleteTrainingSessionHandler(db);

        var result = await handler.HandleAsync(session.Id, trainer.Id, Role.Trainer, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Null(await db.TrainingSessions.FindAsync(session.Id));
    }

    [Fact]
    public async Task HandleAsync_NonScheduledSessionByAdminForAnotherTrainer_DeletesAndReturnsSuccess()
    {
        var (connection, db) = await TestDbHelper.CreateAppDbContextAsync();
        await using var _ = db;
        await using var __ = connection;

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var startTime = DateTime.UtcNow.AddDays(-1).Date.AddHours(10);

        var trainer = new User { Email = "trainer@gymme.com", PasswordHash = "hash1234", Role = Role.Trainer };
        var admin = new User { Email = "admin@gymme.com", PasswordHash = "hash1234", Role = Role.Admin };
        var plan = new GymMe.Models.GymPlan { Name = "Pro", Price = 59.99m };
        db.Users.AddRange(trainer, admin);
        db.Plans.Add(plan);
        await db.SaveChangesAsync();

        var member = new Member { Name = "Alex", DateOfBirth = today.AddYears(-25), GymPlanId = plan.Id };
        db.Members.Add(member);
        await db.SaveChangesAsync();

        var session = new GymMe.Models.TrainingSession
        {
            TrainerId = trainer.Id,
            MemberId = member.Id,
            ScheduleAt = startTime,
            SessionDuration = 60,
            EndTime = startTime.AddMinutes(60),
            FocusArea = "Boxing",
            Status = Status.Cancelled
        };
        db.TrainingSessions.Add(session);
        await db.SaveChangesAsync();

        var handler = new DeleteTrainingSessionHandler(db);

        var result = await handler.HandleAsync(session.Id, admin.Id, Role.Admin, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Null(await db.TrainingSessions.FindAsync(session.Id));
    }
}
