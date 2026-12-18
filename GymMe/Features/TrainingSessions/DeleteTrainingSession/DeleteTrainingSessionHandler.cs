namespace GymMe.Features.TrainingSessions.DeleteTrainingSession;

public class DeleteTrainingSessionHandler(AppDbContext db)
{
    public async Task<Result> HandleAsync(
        int id,
        int userId,
        string role,
        CancellationToken ct = default)
    {
        var session = await db.TrainingSessions.FindAsync([id], ct);
        if (session is null)
            return Result.Fail(new NotFoundError("Training Session", id));

        if (role == nameof(Role.Trainer) && session.TrainerId != userId)
            return Result.Fail(new ForbiddenError("You can only delete your own training sessions!"));

        if (session.Status == Status.Scheduled)
            return Result.Fail(new ConflictError("Cannot delete a scheduled training session! Cancel it first."));

        db.TrainingSessions.Remove(session);
        await db.SaveChangesAsync(ct);

        return Result.Ok();
    }
}
