
namespace GymMe.Models;

public class Membership
{
    public int Id { get; set; }

    public required int MemberId { get; set; }
    public Member Member { get; set; } = null!;

    public required int GymPlanId { get; set; }
    public GymPlan GymPlan { get; set; } = null!;

    public required DateOnly StartDate { get; set; }
    public required DateOnly EndDate { get; set; }

    public required int DurationMonths { get; set; }
    public bool IsActive => EndDate >= DateOnly.FromDateTime(DateTime.UtcNow);
    
    public MembershipStatus Status { get; set; }
}

public enum MembershipStatus
{
    Active,
    Expired
}