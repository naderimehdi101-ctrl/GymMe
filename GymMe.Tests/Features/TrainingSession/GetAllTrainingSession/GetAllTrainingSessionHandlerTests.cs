namespace GymMe.Tests.Features.TrainingSessions;

public class GetAllTrainingSessionHandlerTests
{
    [Fact]
    public async Task HandleAsync_TrainerRole_ReturnsOnlyAssignedSessions()
    {
        var (connection, db) = await TestDbHelper.CreateAppDbContextAsync();
        await using var _ = db;
        await using var __ = connection;

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var baseTime = DateTime.UtcNow.AddDays(1).Date.AddHours(9);

        var trainer1 = new User { Email = "trainer1@gymme.com", PasswordHash = "hash1234", Role = Role.Trainer };
        var trainer2 = new User { Email = "trainer2@gymme.com", PasswordHash = "hash1234", Role = Role.Trainer };
        var plan = new GymMe.Models.GymPlan { Name = "Pro", Price = 59.99m };
        db.Users.AddRange(trainer1, trainer2);
        db.Plans.Add(plan);
        await db.SaveChangesAsync();

        var member1 = new Member { Name = "Alex", DateOfBirth = today.AddYears(-25), GymPlanId = plan.Id };
        var member2 = new Member { Name = "Sam", DateOfBirth = today.AddYears(-28), GymPlanId = plan.Id };
        db.Members.AddRange(member1, member2);
        await db.SaveChangesAsync();

        var session1 = new GymMe.Models.TrainingSession
        {
            TrainerId = trainer1.Id,
            MemberId = member1.Id,
            ScheduleAt = baseTime,
            SessionDuration = 60,
            EndTime = baseTime.AddMinutes(60),
            FocusArea = "Strength",
            Status = Status.Scheduled
        };
        var session2 = new GymMe.Models.TrainingSession
        {
            TrainerId = trainer2.Id,
            MemberId = member2.Id,
            ScheduleAt = baseTime.AddHours(2),
            SessionDuration = 45,
            EndTime = baseTime.AddHours(2).AddMinutes(45),
            FocusArea = "Cardio",
            Status = Status.Scheduled
        };
        var session3 = new GymMe.Models.TrainingSession
        {
            TrainerId = trainer1.Id,
            MemberId = member2.Id,
            ScheduleAt = baseTime.AddHours(4),
            SessionDuration = 60,
            EndTime = baseTime.AddHours(5),
            FocusArea = "Mobility",
            Status = Status.Completed
        };
        db.TrainingSessions.AddRange(session1, session2, session3);
        await db.SaveChangesAsync();

        var handler = new GetAllTrainingSessionHandler(db);

        var result = await handler.HandleAsync(
            trainer1.Id,
            nameof(Role.Trainer),
            new PaginationQuery(),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(2, result.Value.Items.Count);
        Assert.All(result.Value.Items, item => Assert.Equal(trainer1.Id, item.TrainerId));
        Assert.False(result.Value.HasNextPage);
        Assert.Null(result.Value.NextCursor);
    }

    [Fact]
    public async Task HandleAsync_AdminRole_ReturnsAllSessionsAcrossTrainers()
    {
        var (connection, db) = await TestDbHelper.CreateAppDbContextAsync();
        await using var _ = db;
        await using var __ = connection;

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var baseTime = DateTime.UtcNow.AddDays(1).Date.AddHours(9);

        var trainer1 = new User { Email = "trainer1@gymme.com", PasswordHash = "hash1234", Role = Role.Trainer };
        var trainer2 = new User { Email = "trainer2@gymme.com", PasswordHash = "hash1234", Role = Role.Trainer };
        var admin = new User { Email = "admin@gymme.com", PasswordHash = "hash1234", Role = Role.Admin };
        var plan = new GymMe.Models.GymPlan { Name = "Gold", Price = 49.99m };
        db.Users.AddRange(trainer1, trainer2, admin);
        db.Plans.Add(plan);
        await db.SaveChangesAsync();

        var member = new Member { Name = "Alex", DateOfBirth = today.AddYears(-25), GymPlanId = plan.Id };
        db.Members.Add(member);
        await db.SaveChangesAsync();

        db.TrainingSessions.AddRange(
            new GymMe.Models.TrainingSession
            {
                TrainerId = trainer1.Id,
                MemberId = member.Id,
                ScheduleAt = baseTime,
                SessionDuration = 60,
                EndTime = baseTime.AddMinutes(60),
                FocusArea = "Strength",
                Status = Status.Scheduled
            },
            new GymMe.Models.TrainingSession
            {
                TrainerId = trainer2.Id,
                MemberId = member.Id,
                ScheduleAt = baseTime.AddHours(2),
                SessionDuration = 60,
                EndTime = baseTime.AddHours(3),
                FocusArea = "Boxing",
                Status = Status.Scheduled
            }
        );
        await db.SaveChangesAsync();

        var handler = new GetAllTrainingSessionHandler(db);

        var result = await handler.HandleAsync(
            admin.Id,
            nameof(Role.Admin),
            new PaginationQuery(),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(2, result.Value.Items.Count);
        Assert.Equal("Alex", result.Value.Items[0].MemberName);
        Assert.Equal("trainer1@gymme.com", result.Value.Items[0].TrainerEmail);
    }

    [Fact]
    public async Task HandleAsync_WithPageSizeAndLastId_PaginatesResults()
    {
        var (connection, db) = await TestDbHelper.CreateAppDbContextAsync();
        await using var _ = db;
        await using var __ = connection;

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var baseTime = DateTime.UtcNow.AddDays(1).Date.AddHours(8);

        var trainer = new User { Email = "trainer@gymme.com", PasswordHash = "hash1234", Role = Role.Trainer };
        var plan = new GymMe.Models.GymPlan { Name = "Basic", Price = 29.99m };
        db.Users.Add(trainer);
        db.Plans.Add(plan);
        await db.SaveChangesAsync();

        var member = new Member { Name = "Jordan", DateOfBirth = today.AddYears(-26), GymPlanId = plan.Id };
        db.Members.Add(member);
        await db.SaveChangesAsync();

        var session1 = new GymMe.Models.TrainingSession
        {
            TrainerId = trainer.Id,
            MemberId = member.Id,
            ScheduleAt = baseTime,
            SessionDuration = 60,
            EndTime = baseTime.AddMinutes(60),
            FocusArea = "Session 1",
            Status = Status.Scheduled
        };
        var session2 = new GymMe.Models.TrainingSession
        {
            TrainerId = trainer.Id,
            MemberId = member.Id,
            ScheduleAt = baseTime.AddHours(2),
            SessionDuration = 60,
            EndTime = baseTime.AddHours(3),
            FocusArea = "Session 2",
            Status = Status.Scheduled
        };
        var session3 = new GymMe.Models.TrainingSession
        {
            TrainerId = trainer.Id,
            MemberId = member.Id,
            ScheduleAt = baseTime.AddHours(4),
            SessionDuration = 60,
            EndTime = baseTime.AddHours(5),
            FocusArea = "Session 3",
            Status = Status.Scheduled
        };
        db.TrainingSessions.AddRange(session1, session2, session3);
        await db.SaveChangesAsync();

        var handler = new GetAllTrainingSessionHandler(db);

        var firstPage = await handler.HandleAsync(
            trainer.Id,
            nameof(Role.Trainer),
            new PaginationQuery(LastId: null, PageSize: 2),
            CancellationToken.None);

        Assert.True(firstPage.IsSuccess);
        Assert.Equal(2, firstPage.Value.Items.Count);
        Assert.True(firstPage.Value.HasNextPage);
        Assert.Equal(session2.Id, firstPage.Value.NextCursor);

        var secondPage = await handler.HandleAsync(
            trainer.Id,
            nameof(Role.Trainer),
            new PaginationQuery(LastId: firstPage.Value.NextCursor, PageSize: 2),
            CancellationToken.None);

        Assert.True(secondPage.IsSuccess);
        Assert.Single(secondPage.Value.Items);
        Assert.Equal(session3.Id, secondPage.Value.Items[0].Id);
        Assert.False(secondPage.Value.HasNextPage);
        Assert.Null(secondPage.Value.NextCursor);
    }

    [Fact]
    public async Task HandleAsync_NoMatchingSessions_ReturnsEmptyPage()
    {
        var (connection, db) = await TestDbHelper.CreateAppDbContextAsync();
        await using var _ = db;
        await using var __ = connection;

        var trainer = new User { Email = "empty@gymme.com", PasswordHash = "hash1234", Role = Role.Trainer };
        db.Users.Add(trainer);
        await db.SaveChangesAsync();

        var handler = new GetAllTrainingSessionHandler(db);

        var result = await handler.HandleAsync(
            trainer.Id,
            nameof(Role.Trainer),
            new PaginationQuery(),
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Empty(result.Value.Items);
        Assert.False(result.Value.HasNextPage);
        Assert.Null(result.Value.NextCursor);
    }
}
