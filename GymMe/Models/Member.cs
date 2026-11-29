
namespace GymMe.Model;

public class Member
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public DateOnly DateOfBirth { get; set; }

    public int Age => CalculateAge(DateOfBirth);

    private static int CalculateAge(DateOnly dateOfBirth)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var age = today.Year - dateOfBirth.Year;
        if (dateOfBirth > today.AddYears(-age))
            age--;
        return age;
    }

    public int GymPlanId { get; set; }

    public GymPlan GymPlan { get; set; } = null!;

    public int? UserId { get; set; }

    public User? User { get; set; }

    [ConcurrencyCheck]
    public Guid Version { get; set; } = Guid.NewGuid();
}
