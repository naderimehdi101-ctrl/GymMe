namespace GymMe.Features.TrainingSessions.CreateTrainingSession;

public sealed class CreateTrainingSessionValidator : AbstractValidator<TrainingSessionRequest>
{
    public CreateTrainingSessionValidator()
    {
        RuleFor(x => x.MemberId)
            .ValidMemberId();

        RuleFor(x => x.ScheduleAt)
            .ValidScheduleDate();

        RuleFor(x => x.SessionDuration)
            .ValidSessionDuration();

        RuleFor(x => x.FocusArea)
            .ValidFocusArea();
    }
}
