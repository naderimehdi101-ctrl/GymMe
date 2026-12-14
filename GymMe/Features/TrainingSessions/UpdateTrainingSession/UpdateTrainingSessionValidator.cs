namespace GymMe.Features.TrainingSessions.UpdateTrainingSession;

public sealed class UpdateTrainingSessionValidator : AbstractValidator<UpdateTrainingSessionRequest>
{
    public UpdateTrainingSessionValidator()
    {
        RuleFor(x => x.ScheduleAt)
            .ValidScheduleDate();

        RuleFor(x => x.SessionDuration)
            .ValidSessionDuration();

        RuleFor(x => x.FocusArea)
            .ValidFocusArea();
    }
}
