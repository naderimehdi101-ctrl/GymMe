
namespace GymMe.Model;

public class TrainingSession
{
    public int Id { get; set; } 
    public int TrainerId { get; set; }
    public User Trainer { get; set; } = null!;
    public int MemberId { get; set; }
    public Member Member { get; set; } = null!;
    public DateTime ScheduleAt { get; set; }
    public int SessionDuration { get; set; }
    public DateTime EndTime { get; set; }
    public string FocusArea { get; set; } = string.Empty;
    public Status Status { get; set; } = Status.Scheduled;
}

public enum Status
{
    Scheduled,
    Completed,
    Cancelled
}