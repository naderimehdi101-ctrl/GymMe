namespace GymMe.Features.TrainingSessions.UpdateTrainingSession;

public sealed record UpdateTrainingSessionRequest(
    DateTime ScheduleAt,
    int SessionDuration,
    string FocusArea
);

public sealed class UpdateTrainingSessionHandler(AppDbContext db)
{
    public async Task<Result> HandleAsync(
        int id,
        int trainerId,
        UpdateTrainingSessionRequest request,
        CancellationToken ct = default)
    {
        var session = await db.TrainingSessions.FindAsync([id], ct);
        if (session is null)
            return Result.Fail(new NotFoundError("Training Session", id));

        if (session.TrainerId != trainerId)
            return Result.Fail(new ForbiddenError("You can only update your own training sessions!"));

        if (session.Status != Status.Scheduled)
            return Result.Fail(new ConflictError($"Cannot update a session with status '{session.Status}'!"));

        var newEnd = request.ScheduleAt.AddMinutes(request.SessionDuration);

        var hasSessionConflict = await db.TrainingSessions
            .Where(x => x.Id != id
                && (x.TrainerId == trainerId || x.MemberId == session.MemberId)
                && x.Status == Status.Scheduled)
            .AnyAsync(existing => existing.ScheduleAt < newEnd && existing.EndTime > request.ScheduleAt, ct);

        if (hasSessionConflict)
            return Result.Fail(new ConflictError("The trainer or member already has a scheduled session overlapping this time slot!"));

        session.ScheduleAt = request.ScheduleAt;
        session.SessionDuration = request.SessionDuration;
        session.EndTime = newEnd;
        session.FocusArea = request.FocusArea;

        await db.SaveChangesAsync(ct);

        return Result.Ok();
    }
}
