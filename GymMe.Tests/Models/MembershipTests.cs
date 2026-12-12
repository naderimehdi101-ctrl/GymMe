
namespace GymMe.Tests.Models;

public class MembershipTests
{
    [Theory]
    [InlineData(1, true)]
    [InlineData(0, true)]
    [InlineData(-1, false)]
    public void IsActive_BasedOnEndDate_ReturnsExpectedResult(int daysOffset, bool expected)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var membership = new Membership()
        {
            MemberId = 1,
            GymPlanId = 1,
            StartDate = today.AddMonths(-1),
            EndDate = today.AddDays(daysOffset),
            DurationMonths = 1
        };

        Assert.Equal(expected, membership.IsActive);
    }
}
