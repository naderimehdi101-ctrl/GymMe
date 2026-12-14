namespace GymMe.Features.TrainingSessions.GetAllTrainingSessions;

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

public class GetAllTrainingSessionHandler(AppDbContext db)
{
    public async Task<Result<CursorPagedResponse<TrainingSessionResponse>>> HandleAsync(
        int userId,
        string role,
        PaginationQuery query,
        CancellationToken ct = default)
    {
        var sessionsQuery = db.TrainingSessions.AsNoTracking();

        // Trainers see only their assigned sessions; Admins see all
        if (role == nameof(Role.Trainer))
        {
            sessionsQuery = sessionsQuery.Where(x => x.TrainerId == userId);
        }

        var pagedSessions = await sessionsQuery
            .Where(x => query.LastId == null || x.Id > query.LastId)
            .OrderBy(x => x.Id)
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
            .ToCursorPageAsync(query.LastId, query.PageSize, x => x.Id, ct);

        return Result.Ok(pagedSessions);
    }
}
