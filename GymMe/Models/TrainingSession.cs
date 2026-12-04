
namespace GymMe.Model;

public class TrainingSession
{
    public int Id { get; set; } 
    public required int TrainerId { get; set; }
    public User Trainer { get; set; } = null!;
    public required int MemberId { get; set; }
    public Member Member { get; set; } = null!;
    public required DateTime ScheduleAt { get; set; }
    public required int SessionDuration { get; set; }
    public required DateTime EndTime { get; set; }
    public required string FocusArea { get; set; } = string.Empty;
    public Status Status { get; set; } = Status.Scheduled;
}

public enum Status
{
    Scheduled,
    Completed,
    Cancelled
}