
namespace GymMe.Features.TrainingSessions.CreateTrainingSession;

public sealed record TrainingSessionRequest(
    int MemberId,
    DateTime ScheduleAt,
    int SessionDuration,
    string FocusArea
    );

public sealed record TrainingSessionResponse(
    int Id, 
    int TrainerId,
    int MemberId,
    string MemberName,
    DateTime ScheduledAt,
    DateTime EndTime,
    int SessionDuration,
    string FocusArea,
    Status Status);

public sealed class CreateTrainingSessionHandler(AppDbContext db)
{
    public async Task<Result<TrainingSessionResponse>> HandleAsync(
        int trainerId,
        TrainingSessionRequest request,
        CancellationToken ct)
    {
        var newEnd = request.ScheduleAt.AddMinutes(request.SessionDuration);
        
        var trainer = await db.Users.FirstOrDefaultAsync(x => x.Id == trainerId && x.Role == Role.Trainer);
        if(trainer is null)
            return Result.Fail<TrainingSessionResponse>(new NotFoundError("Trainer", trainerId));
        
        var member = await db.Members.FindAsync([request.MemberId], ct);
        if(member is null)
            return Result.Fail<TrainingSessionResponse>(new NotFoundError("Member", request.MemberId));
            
        var hasMembership = await db.Memberships
        .Where(x => x.MemberId == member.Id)
        .AnyAsync(x => x.EndDate >= DateOnly.FromDateTime(DateTime.UtcNow), ct);
        if(!hasMembership)
            return Result.Fail<TrainingSessionResponse>(new ConflictError("Member has no active membership!"));
            
        var hasSessionConflict = await db.TrainingSessions
            .Where(x => (x.TrainerId == trainerId || x.MemberId == request.MemberId)&& x.Status == Status.Scheduled)
            .AnyAsync(existing => existing.ScheduleAt < newEnd && existing.EndTime > request.ScheduleAt, ct);   
        
        if(hasSessionConflict)
            return Result.Fail<TrainingSessionResponse>(new ConflictError
                ("The trainer or member already has a scheduled session overlapping this time slot!"));
               
        var newSession = new TrainingSession
        {
            TrainerId = trainerId,
            MemberId = member.Id,
            ScheduleAt = request.ScheduleAt,
            SessionDuration = request.SessionDuration,
            EndTime = newEnd,
            FocusArea = request.FocusArea
        };
        
        db.TrainingSessions.Add(newSession);
        await db.SaveChangesAsync(ct);

        return Result.Ok(new TrainingSessionResponse(
            newSession.Id,
            trainer.Id,
            member.Id,
            member.Name,
            newSession.ScheduleAt,
            newSession.EndTime,
            newSession.SessionDuration,
            newSession.FocusArea,
            newSession.Status
        ));
    }
}