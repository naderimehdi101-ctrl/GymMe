namespace GymMe.Features.TrainingSessions.GetTrainingSession;

public sealed record TrainingSessionResponse(
    int Id,
    int TrainerId,
    string TrainerEmail,
    int MemberId,
    string MemberName,
    DateTime ScheduledAt,
    DateTime EndTime,
    int SessionDuration,
    string FocusArea,
    Status Status
);

public sealed class GetTrainingSessionHandler(AppDbContext db)
{
    public async Task<Result<TrainingSessionResponse>> HandleAsync(
        int id,
        int userId,
        Role role,
        CancellationToken ct = default)
    {
        var session = await db.TrainingSessions
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new TrainingSessionResponse(
                x.Id,
                x.TrainerId,
                x.Trainer.Email,
                x.MemberId,
                x.Member.Name,
                x.ScheduleAt,
                x.EndTime,
                x.SessionDuration,
                x.FocusArea,
                x.Status
            ))
            .FirstOrDefaultAsync(ct);

        if (session is null)
            return Result.Fail<TrainingSessionResponse>(new NotFoundError("Training Session", id));

        if (role == Role.Trainer && session.TrainerId != userId)
            return Result.Fail<TrainingSessionResponse>(new ForbiddenError("You are not authorized to view this training session!"));

        return Result.Ok(session);
    }
}
